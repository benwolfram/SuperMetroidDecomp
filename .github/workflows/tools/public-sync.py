"""Publishes a version tag of this, the private repository, to the public one as a single commit.

The commit holds the tag's files, and goes on top of the public branch named as the branch the tag is on here, so that
it carries every change since that branch was last synced; a public branch not there yet is started from the public
commit of the nearest earlier tag, or from the public main. It is tagged there with the same tag and its message, the
release notes, which is what releases it: the public repository's own workflows, its main's, put by every sync in place
of this one's, build it. See docs/releases.md.

Run by .github/workflows/public-sync.yml as: python .github/workflows/tools/public-sync.py TAG, with the public repository as the remote
`public`, the tag's Git LFS files fetched, and the author given by Git's GIT_AUTHOR_* and GIT_COMMITTER_* variables.
"""
import os
import subprocess
import sys
import tempfile

#: The public repository's own, its main's, put in every sync: it releases on tags, where this one syncs.
WORKFLOWS = ".github/workflows"

#: The agents' own tools and files, which are this repository's working alone and never go public.
AGENTS = "Agents"


def git(*args, env=None, data=None):
    given = None if data is None else data.encode("utf-8")
    return subprocess.run(["git", *args], check=True, stdout=subprocess.PIPE, env=env, input=given).stdout.decode("utf-8").strip()


def has(revision):
    return subprocess.run(["git", "cat-file", "-e", revision], stderr=subprocess.DEVNULL).returncode == 0


def branch_of(commit):
    # The branch the tag is on is the one whose own line (its first parents) holds the commit: a release branch's commits
    # that its merge brought into main are on main's history but not on main's own line. A branch cut from main has
    # main's line up to where it was cut on its own line too, so a commit main's line holds is main's.
    branches = []
    for ref in git("for-each-ref", "--format=%(refname)", "refs/remotes/origin").splitlines():
        branch = ref.removeprefix("refs/remotes/origin/")
        if branch != "HEAD" and commit in git("rev-list", "--first-parent", ref).splitlines():
            branches.append(branch)
    if "main" in branches:
        return "main"
    if len(branches) != 1:
        raise ValueError(f"{commit} is on the own line of {', '.join(branches) or 'no branch'}, so which branch it is on "
                         "cannot be told.")
    return branches[0]


def parent_of(branch, commit, tag):
    if has(f"refs/public/heads/{branch}"):
        return git("rev-parse", f"refs/public/heads/{branch}")
    # A branch new to the public repository starts from the public commit of the nearest tag before this one.
    nearest = None
    for ref in git("for-each-ref", "--format=%(refname)", "refs/public/tags").splitlines():
        name = ref.removeprefix("refs/public/tags/")
        if name == tag or not has(f"refs/tags/{name}"):
            continue
        tagged = git("rev-parse", f"refs/tags/{name}^{{commit}}")
        if subprocess.run(["git", "merge-base", "--is-ancestor", tagged, commit]).returncode != 0:
            continue
        distance = int(git("rev-list", "--count", f"{tagged}..{commit}"))
        if nearest is None or distance < nearest[0]:
            nearest = (distance, git("rev-parse", f"{ref}^{{commit}}"))
    if nearest:
        return nearest[1]
    return git("rev-parse", "refs/public/heads/main")


def tree_of(commit):
    # The tag's files, with the public repository's own workflows in place of this one's: its main's, whatever branch the
    # commit goes on, as a branch started from an older tag's commit has that tag's workflows, which its release would
    # otherwise run (v2.0.6, its release.yml before RELEASE_CODE_BASE). The agents' folder is left out.
    with tempfile.TemporaryDirectory() as folder:
        env = dict(os.environ, GIT_INDEX_FILE=os.path.join(folder, "index"))
        git("read-tree", commit, env=env)
        git("rm", "-r", "--cached", "-q", "--ignore-unmatch", "--", WORKFLOWS, AGENTS, env=env)
        git("read-tree", f"--prefix={WORKFLOWS}/", f"refs/public/heads/main:{WORKFLOWS}", env=env)
        return git("write-tree", env=env)


def tagged_with_notes(tag, commit):
    # The tag for the public commit, with the message of this repository's: the release notes, which the public release shows.
    if git("cat-file", "-t", f"refs/tags/{tag}") != "tag":
        raise ValueError(f"{tag} carries no release notes: it has no message.")
    notes = git("cat-file", "tag", f"refs/tags/{tag}").partition("\n\n")[2]
    tagger = git("var", "GIT_COMMITTER_IDENT")
    return git("mktag", data=f"object {commit}\ntype commit\ntag {tag}\ntagger {tagger}\n\n{notes}\n")


def main():
    tag = sys.argv[1]
    commit = git("rev-parse", f"refs/tags/{tag}^{{commit}}")
    git("fetch", "--no-tags", "public", "+refs/heads/*:refs/public/heads/*", "+refs/tags/*:refs/public/tags/*")
    if has(f"refs/public/tags/{tag}"):
        raise ValueError(f"The public repository already has {tag}.")
    branch = branch_of(commit)
    parent = parent_of(branch, commit, tag)
    synced = git("commit-tree", tree_of(commit), "-p", parent, "-m", f"{tag} sync")
    noted = tagged_with_notes(tag, synced)
    print(f"{tag} ({commit}, on {branch}) is {synced} on the public {branch}, after {parent}.")
    # The Git LFS files the commit's tree points to go first, so that nothing public points to a file not there.
    objects = [line.split()[0] for line in git("lfs", "ls-files", "--long", synced).splitlines()]
    if objects:
        subprocess.run(["git", "lfs", "push", "--object-id", "public", *objects], check=True)
    subprocess.run(["git", "push", "--atomic", "public", f"{synced}:refs/heads/{branch}", f"{noted}:refs/tags/{tag}"],
                   check=True)


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(f"Public sync error: {error}", file=sys.stderr)
        sys.exit(1)
