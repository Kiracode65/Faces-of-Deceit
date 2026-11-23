using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    [SerializeField] private Transform parentToSpawnCharacterInto;
    [SerializeField] private float timeTillNextSpawn = 0;
    [SerializeField] private float minTimeBetweenCharacters = 5;
    [SerializeField] private float maxTimeBetweenCharacters = 10;

    [SerializeField] private CharacterScriptable[] possibleRandomCharacters;

    [Header("Used for fixed experience, leave empty for pure random")]
    [SerializeField] private bool useFixedCharacters;
    [SerializeField] private bool revertToRandomAfterwards;
    [SerializeField] private CharacterScriptable[] fixedSpawningCharacters;
    [SerializeField] private int fixedSpawningIndex = 0;

    [SerializeField] private Character currentChar;
    [SerializeField] private CharacterScriptable currentCharScriptable;


    private void Start()
    {
        if(SaveData.instance != null && SaveData.instance.hasLoadedData)
        {
            useFixedCharacters = SaveData.instance.currentData.usingFixedSpawning;
            fixedSpawningIndex = SaveData.instance.currentData.currentFixedSpawningIndex;

       
            if(SaveData.instance.currentData.currentCharacter != null)
            {
                Debug.Log("Spawning from save");
                currentCharScriptable = SaveData.instance.currentData.currentCharacter;
                SpawnCharacter(currentCharScriptable, SaveData.instance.currentData.currentCharacterStage);
            }
            else
            {
                SpawnNextCharacter();
            }
        }
        else
        {
            SpawnNextCharacter();
        }
    }

    private void FixedUpdate()
    {
        if(timeTillNextSpawn > 0)
        {
            timeTillNextSpawn -= Time.fixedDeltaTime;

            if(timeTillNextSpawn <= 0 )
            {
                SpawnNextCharacter();
            }
        }
    }

    private void SpawnNextCharacter()
    {
        if (currentChar != null)
        {
            Debug.LogError("Tried to spawn character while one already exists");
            return;
        }

        if (useFixedCharacters)
        {
            if(fixedSpawningIndex >= fixedSpawningCharacters.Length)
            {
                Debug.Log("No more fixed spawning characters");

                if (revertToRandomAfterwards)
                {
                    Debug.Log("Continuing with random characters");
                    useFixedCharacters = false;
                    SpawnNextCharacter();
                }
                else
                {
                    return;
                }
            }
            else
            {
                SpawnCharacter(fixedSpawningCharacters[fixedSpawningIndex]);
            }


        }
        else
        {
            SpawnCharacter(possibleRandomCharacters[Random.Range(0, possibleRandomCharacters.Length - 1)]);
        }
    }

    public void SpawnCharacter(CharacterScriptable characterInfo, int jumpToStage = 0)
    {
        if(currentChar != null)
        {
            Debug.LogError("Tried to spawn character while one already exists");
            return;
        }

        if(SaveData.instance != null && SaveData.instance.hasLoadedData)
        {
            SaveData.instance.currentData.currentCharacter = characterInfo;
        }

        currentCharScriptable = characterInfo;
        currentChar = Instantiate(characterInfo.characterPrefab, parentToSpawnCharacterInto);
        currentChar.Initialise(jumpToStage);
        currentChar.onCharacterCompleted.AddListener(OnCharacterCompleted);

        Debug.Log("Spawned character: " + currentChar.name);
    }

    private void OnCharacterCompleted()
    {
        if (SaveData.instance != null && SaveData.instance.hasLoadedData)
        {
            SaveData.instance.currentData.currentCharacterStage = 0;
            SaveData.instance.currentData.currentCharacter = null;
        }
        if (useFixedCharacters)
        {
            fixedSpawningIndex++;
            if (SaveData.instance != null && SaveData.instance.hasLoadedData) SaveData.instance.currentData.currentFixedSpawningIndex = fixedSpawningIndex;
        }

        timeTillNextSpawn = Random.Range(minTimeBetweenCharacters, maxTimeBetweenCharacters);
        currentCharScriptable = null;
    }
}
