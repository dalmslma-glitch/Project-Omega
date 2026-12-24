# PROJECT OMEGA — import and register the first Commander voice takes.
# Run from Unreal Editor: Tools > Execute Python Script.
# Requires the Editor Scripting Utilities and Python Editor Script Plugin.
#
# This script imports the committed WAV sources (if not already imported),
# creates / updates the DialogueBank Data Asset, and saves it.
# It does not replace the need for PIE / Android playback QA.

import os
import unreal

VOICE_DIR = "/Game/Audio/Voice"
BANK_DIR = "/Game/Dialogue"
BANK_NAME = "DA_OperationZero_DialogueBank"
BANK_OBJECT_PATH = BANK_DIR + "/" + BANK_NAME + "." + BANK_NAME

SOURCE_FILES = {
    "AR": "Omega Commander Arabic Clean.wav",
    "TR": "Omega Commander Turkish Clean.wav",
}

SUBTITLES = {
    "AR": "أسمعك بوضوح. الفريق جاهز، وننتظر الإشارة.",
    "TR": "Seni net duyuyorum. Ekip hazır, işareti bekliyoruz.",
}


def log(message):
    unreal.log("[OmegaVoiceImport] " + str(message))


def ensure_soundwave(filename):
    asset_name = os.path.splitext(filename)[0]
    object_path = VOICE_DIR + "/" + asset_name + "." + asset_name
    sound = unreal.EditorAssetLibrary.load_asset(object_path)
    if sound:
        return sound

    source_path = os.path.join(unreal.Paths.project_content_dir(), "Audio", "Voice", filename)
    if not os.path.isfile(source_path):
        raise RuntimeError("Missing committed WAV source: " + source_path)

    task = unreal.AssetImportTask()
    task.set_editor_property("filename", source_path)
    task.set_editor_property("destination_path", VOICE_DIR)
    task.set_editor_property("automated", True)
    task.set_editor_property("replace_existing", True)
    task.set_editor_property("save", True)
    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])

    imported_paths = task.get_editor_property("imported_object_paths")
    for imported_path in imported_paths:
        imported = unreal.EditorAssetLibrary.load_asset(imported_path)
        if imported:
            log("Imported " + imported_path)
            return imported

    sound = unreal.EditorAssetLibrary.load_asset(object_path)
    if not sound:
        raise RuntimeError("Unreal did not produce a SoundWave for " + filename)
    return sound


def get_or_create_bank():
    bank = unreal.EditorAssetLibrary.load_asset(BANK_OBJECT_PATH)
    if bank:
        return bank

    unreal.EditorAssetLibrary.make_directory(BANK_DIR)
    factory = unreal.DataAssetFactory()
    factory.set_editor_property("data_asset_class", unreal.OmegaDialogueBank)
    bank = unreal.AssetToolsHelpers.get_asset_tools().create_asset(
        BANK_NAME, BANK_DIR, unreal.OmegaDialogueBank, factory
    )
    if not bank:
        raise RuntimeError("Could not create " + BANK_OBJECT_PATH)
    return bank


def localized_line(subtitle, sound):
    localized = unreal.OmegaLocalizedDialogue()
    localized.set_editor_property("subtitle", subtitle)
    localized.set_editor_property("voice_audio", sound)
    return localized


def main():
    arabic_sound = ensure_soundwave(SOURCE_FILES["AR"])
    turkish_sound = ensure_soundwave(SOURCE_FILES["TR"])

    bank = get_or_create_bank()
    line = unreal.OmegaDialogueLine()
    line.set_editor_property("dialogue_id", "OPZ_002")
    line.set_editor_property("localizations", {
        unreal.OmegaVoiceLanguage.ARABIC: localized_line(SUBTITLES["AR"], arabic_sound),
        unreal.OmegaVoiceLanguage.TURKISH: localized_line(SUBTITLES["TR"], turkish_sound),
    })

    # Preserve other dialogue rows if this bank already contains them.
    rows = list(bank.get_editor_property("dialogue_lines"))
    rows = [row for row in rows if str(row.get_editor_property("dialogue_id")) != "OPZ_002"]
    rows.append(line)
    bank.set_editor_property("dialogue_lines", rows)

    if not unreal.EditorAssetLibrary.save_loaded_asset(bank):
        raise RuntimeError("Could not save DialogueBank asset")

    log("Saved " + BANK_OBJECT_PATH)
    log("OPZ_002 now has Arabic and Turkish SoundWave references.")
    log("English remains intentionally unassigned until a real English take exists.")
    log("Next: verify both language selections and subtitle/audio pairing in PIE, then Android.")


main()
