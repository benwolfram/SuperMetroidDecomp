import importlib.util
import os
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("android_build", ROOT / "tools/android_build.py")
android_build = importlib.util.module_from_spec(spec)
spec.loader.exec_module(android_build)

PRESETS = """[preset.0]

name="Android"
platform="Android"

[preset.0.options]

package/unique_name="org.supermetroid.rebirth"
package/name="Super Metroid Rebirth"

[preset.1]

name="Android Movie"
platform="Android"

[preset.1.options]

package/unique_name="org.supermetroid.rebirth.movie"
package/name="Rebirth Movie"
"""


class AndroidBuildTests(unittest.TestCase):
    def test_renamed_changes_only_the_android_preset(self):
        text = android_build.renamed(PRESETS, "org.example.test", "Test")
        self.assertIn('package/unique_name="org.example.test"\npackage/name="Test"', text)
        self.assertIn('package/unique_name="org.supermetroid.rebirth.movie"\npackage/name="Rebirth Movie"', text)
        self.assertEqual(text.count("org.example.test"), 1)

    def test_renamed_holds_for_the_project_presets(self):
        presets = (ROOT / "godot/export_presets.cfg").read_text(encoding="utf-8")
        text = android_build.renamed(presets, "org.example.test", "Test")
        self.assertEqual(android_build.release_package(text), "org.example.test")
        self.assertIn('package/unique_name="org.supermetroid.rebirth.movie"', text)
        self.assertEqual(len(text.splitlines()), len(presets.splitlines()))

    def test_renamed_refuses_presets_without_android_or_with_a_key_twice(self):
        with self.assertRaisesRegex(ValueError, 'no preset named "Android"'):
            android_build.renamed(PRESETS.replace('name="Android"\n', 'name="Phone"\n'), "a.b", "c")
        doubled = PRESETS.replace('package/name="Super Metroid Rebirth"\n',
                                  'package/name="Super Metroid Rebirth"\npackage/name="Again"\n')
        with self.assertRaisesRegex(ValueError, "sets package/name 2 times"):
            android_build.renamed(doubled, "a.b", "c")

    def test_renamed_refuses_what_the_presets_cannot_hold(self):
        for label in ('My "Test"', "Rebirth\\Test"):
            with self.assertRaisesRegex(ValueError, "cannot hold"):
                android_build.renamed(PRESETS, "a.b", label)

    def test_template_folder_is_the_editors_own_version(self):
        self.assertEqual(android_build.template_folder("4.7.2.stable.mono.official.ed1daf0bf\n"), "4.7.2.stable.mono")
        with self.assertRaisesRegex(android_build.Missing, "not a Godot .NET editor"):
            android_build.template_folder("4.7.2.stable.official.ed1daf0bf")

    def test_release_package_reads_the_android_preset(self):
        self.assertEqual(android_build.release_package(PRESETS), "org.supermetroid.rebirth")
        presets = (ROOT / "godot/export_presets.cfg").read_text(encoding="utf-8")
        self.assertEqual(android_build.release_package(presets), "org.supermetroid.rebirth")

    def test_ndk_host_names_this_machine(self):
        with patch.object(android_build.os, "name", "posix"), patch.object(android_build.sys, "platform", "darwin"):
            self.assertEqual(android_build.ndk_host(), "darwin-x86_64")
        with patch.object(android_build.os, "name", "posix"), patch.object(android_build.sys, "platform", "linux"):
            self.assertEqual(android_build.ndk_host(), "linux-x86_64")

    def test_godot_data_is_beside_a_self_contained_macos_editor(self):
        with tempfile.TemporaryDirectory() as root:
            app = Path(root) / "Godot_mono.app"
            godot = app / "Contents/MacOS/Godot"
            godot.parent.mkdir(parents=True)
            godot.touch()
            with patch.object(android_build.sys, "platform", "darwin"), patch.object(android_build.os, "name", "posix"):
                self.assertEqual(android_build.godot_data(godot), (Path.home() / "Library/Application Support/Godot",) * 2)
                (Path(root) / "._sc_").touch()
                self.assertEqual(android_build.godot_data(godot), (Path(root) / "editor_data",) * 2)

    def test_godot_data_follows_xdg_on_linux(self):
        with tempfile.TemporaryDirectory() as root:
            godot = Path(root) / "Godot"
            godot.touch()
            with patch.object(android_build.sys, "platform", "linux"), patch.object(android_build.os, "name", "posix"), \
                    patch.dict(os.environ, {"XDG_DATA_HOME": "/data", "XDG_CONFIG_HOME": "/config"}):
                self.assertEqual(android_build.godot_data(godot), (Path("/data/godot"), Path("/config/godot")))

    def test_machine_says_what_is_missing_and_how_to_get_it(self):
        with patch.dict(os.environ, {}, clear=True):
            with self.assertRaisesRegex(android_build.Missing, "GODOT4_BIN is not set.*Download Godot .NET"):
                android_build.Machine()
        with tempfile.TemporaryDirectory() as root, patch.dict(os.environ, {"GODOT4_BIN": root, "JAVA_HOME": root,
                                                                            "ANDROID_HOME": root}, clear=True):
            with self.assertRaisesRegex(android_build.Missing, "has no NDK.*sdkmanager"):
                android_build.Machine()
            with patch.dict(os.environ, {"JAVA_HOME": root + "/nowhere"}):
                with self.assertRaisesRegex(android_build.Missing, "JAVA_HOME names .*nowhere, which does not exist"):
                    android_build.Machine()


if __name__ == "__main__":
    unittest.main()
