"""Resolve logical manifest keys without changing sprite or audio identifiers."""
from pathlib import Path

ASSETS = Path(__file__).resolve().parents[1] / "Assets"
PROJECT = ASSETS / "_Project"


def file_stem(key):
    return "".join(word[0].upper() + word[1:] for word in key.split("_"))


class AssetPaths:
    def __init__(self, feature):
        self.feature = feature
        self.data = PROJECT / "Data" / feature
        self.art = PROJECT / "Art/Sprites" / feature
        self.sfx = PROJECT / "Audio/SFX" / feature
        self.music = PROJECT / "Audio/Music" / feature
        self.manifests = self.data / "Manifests"
        self.notes = self.data / "Assets.md"

    def texture(self, key):
        if ((self.feature == "StormRoofRun" and key not in
             {"atlas", "icon_seeds", "roof_keeper", "villager_portrait"}) or
                (self.feature == "MilkMoon" and key == "ripple_ring")):
            return ASSETS / self.feature / "Art" / (key + ".png")
        return self.art / (file_stem(key) + ".png")

    def clip(self, key):
        if self.feature == "StormRoofRun":
            folder = self.music if key in {"storm_run_loop", "village_storm_intro_loop"} else self.sfx
            return folder / (key + ".ogg")
        if self.feature == "MilkMoon" and key in {"ring_pulse", "cow_snore_loop"}:
            return ASSETS / self.feature / "Audio" / (key + ".ogg")
        if key.startswith("mm_lullaby"):
            return self.music / ("BGM_" + file_stem(key) + ".ogg")
        return self.sfx / ("SFX_" + file_stem(key) + ".ogg")

    def prepare(self):
        folders = [self.art, self.sfx, self.manifests]
        if self.feature in {"MilkMoon", "StormRoofRun"}:
            folders.extend([self.music, ASSETS / self.feature / "Art"])
        if self.feature == "MilkMoon":
            folders.append(ASSETS / self.feature / "Audio")
        for folder in folders:
            folder.mkdir(parents=True, exist_ok=True)
