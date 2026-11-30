using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.Events;

public class FaceSellingCharacter : Character
{
    public FaceScriptable faceToSell;

    [SerializeField] private DialogueSegmentScriptable priceRefusalReaction;
    [SerializeField] private DialogueSegmentScriptable itemRejectedReaction;

    [Space]
    [SerializeField] private DialogueSegmentScriptable lowPriceReaction;
    [SerializeField] private DialogueSegmentScriptable expectedPriceReaction;
    [SerializeField] private DialogueSegmentScriptable highPriceReaction;

    [Space]
    [SerializeField] private DialogueSegmentScriptable endingDialogue;

    public UnityEvent onPriceRefused;
    public UnityEvent onLowPrice;
    public UnityEvent onExpectedPrice;
    public UnityEvent onHighPrice;

    [Space]
    public UnityEvent onCompletedProceedureLowPrice;
    public UnityEvent onCompletedProceedureExpectedPrice;
    public UnityEvent onCompletedProceedureHighPrice;

    [Min(0)]
    [SerializeField] private int absoluteMinPrice = 100;
    [Min(0)]
    [SerializeField] private int minExpectedPrice = 200;
    [Min(0)]
    [SerializeField] private int maxExpectedPrice = 400;

    private int setPrice;

    public override void StartStage(int stage)
    {
        base.StartStage(stage);

        switch (stage)
        {
            case 0: // entry dialogue
                DialogueSystem.instance.StartDialogue(entryDialogue);
                break;

            case 1:
                FacePriceSetter.Instance.OpenPopup(faceToSell);
                FacePriceSetter.Instance.onPriceSet.AddListener(PriceSet);
                FacePriceSetter.Instance.onItemRejected.AddListener(ItemRejected);

                break;

            case 2:
                if(setPrice < absoluteMinPrice) // price was set
                {
                    DialogueSystem.instance.StartDialogue(priceRefusalReaction);
                    onPriceRefused.Invoke();
                } 
                else if (setPrice < minExpectedPrice)
                {
                    DialogueSystem.instance.StartDialogue(lowPriceReaction);
                    onLowPrice?.Invoke();
                }
                else if (setPrice > maxExpectedPrice)
                {
                    DialogueSystem.instance.StartDialogue(highPriceReaction);
                    onHighPrice?.Invoke();
                }
                else
                {
                    DialogueSystem.instance.StartDialogue(expectedPriceReaction);
                    onExpectedPrice?.Invoke();
                }
                break;

            case 3: // proceedure

                if (setPrice < absoluteMinPrice) // leaving if the price isnt okay
                {
                    Destroy(gameObject);
                }
                else
                {
                    ProcedureFadeCanvas canvas = FindAnyObjectByType<ProcedureFadeCanvas>();

                    if(canvas != null)
                    {
                        canvas.StartProcedureFade();
                        canvas.onProceedureComplete.AddListener(AdvanceStage);
                    }
                }
                
                
                break;

            case 4:
               if (setPrice < minExpectedPrice)
                {
                    DialogueSystem.instance.StartDialogue(endingDialogue);
                    AddFaceToInventory();
                    ScoreManager.instance.ChangeScore(- setPrice);
                    onCompletedProceedureLowPrice?.Invoke();
                }
                else if (setPrice > maxExpectedPrice)
                {
                    DialogueSystem.instance.StartDialogue(endingDialogue);
                    AddFaceToInventory();
                    ScoreManager.instance.ChangeScore(- setPrice);
                    onCompletedProceedureHighPrice?.Invoke();
                }
                else
                {
                    DialogueSystem.instance.StartDialogue(endingDialogue);
                    AddFaceToInventory();
                    ScoreManager.instance.ChangeScore(- setPrice);
                    onCompletedProceedureExpectedPrice?.Invoke();
                }
                break;

            default:
                onCharacterCompleted.Invoke();
                Destroy(gameObject);
                break;
        }
    }

    private void PriceSet(int price)
    {
        setPrice = price;
        FacePriceSetter.Instance.onPriceSet.RemoveListener(PriceSet);
        AdvanceStage();
    }

    private void ItemRejected()
    {
        currentStage = -10;
        if (SaveData.instance != null && SaveData.instance.hasLoadedData) SaveData.instance.currentData.currentCharacterStage = currentStage;
        DialogueSystem.instance.StartDialogue(itemRejectedReaction);
    }

    private void AddFaceToInventory()
    {
        storedFace faceDetails = new storedFace();
        faceDetails.faceScriptable = faceToSell;
        faceDetails.assignedValue = setPrice;
        InventoryManager.Instance.StoreFace(faceDetails);
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        FacePriceSetter.Instance.onPriceSet.RemoveListener(PriceSet);
    }
}
