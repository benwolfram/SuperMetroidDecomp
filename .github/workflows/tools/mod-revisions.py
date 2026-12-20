"""Raises by one the revision of each mod a push changed a file of, in Mods/mods.json.

Usage: python mod-revisions.py BEFORE AFTER

A mod's files are its folder Mods/<id>/Release/; a mod is changed where a file there differs between the commits BEFORE
and AFTER. Its revision in Mods/mods.json, "revision", is raised by one, a mod with none given 1, and the file is written
again as it was written before, two spaces to a level. A changed folder of a mod the list does not name, one taken
away, is passed over. Prints the ids of the mods raised, one to a line.
"""

import json
import re
import subprocess
import sys

LIST = 'Mods/mods.json'
MOD_FILE = re.compile(r'^Mods/([^/]+)/Release/')


def main(before, after):
    changed = subprocess.run(['git', 'diff', '--name-only', '--no-renames', before, after],
                             check=True, capture_output=True, text=True).stdout.splitlines()
    ids = sorted({match.group(1) for match in map(MOD_FILE.match, changed) if match})
    with open(LIST, encoding='utf-8') as file:
        listed = json.load(file)
    raised = [mod for mod in ids if mod in listed['mods']]
    for mod in raised:
        described = listed['mods'][mod]
        revision = described.get('revision', 0) + 1
        if 'revision' in described:
            described['revision'] = revision
        else:
            # A mod given its first revision has it after its description, where the list's other mods have theirs.
            after_key = 'description' if 'description' in described else 'name'
            listed['mods'][mod] = {key: value for pair in (
                [(key, value), ('revision', revision)] if key == after_key else [(key, value)]
                for key, value in described.items()) for key, value in pair}
    if raised:
        with open(LIST, 'w', encoding='utf-8', newline='\n') as file:
            file.write(json.dumps(listed, indent=2, ensure_ascii=False) + '\n')
    for mod in raised:
        print(mod)


if __name__ == '__main__':
    if len(sys.argv) != 3:
        sys.exit('Usage: python mod-revisions.py BEFORE AFTER')
    main(sys.argv[1], sys.argv[2])
