#include "OmegaDialogueBank.h"

const FOmegaDialogueLine* UOmegaDialogueBank::FindDialogue(FName DialogueId) const
{
    return DialogueLines.FindByPredicate(
        [DialogueId](const FOmegaDialogueLine& Line)
        {
            return Line.DialogueId == DialogueId;
        });
}
