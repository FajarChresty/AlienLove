using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    [CreateAssetMenu(fileName = "PersonalCharacter", menuName = "AlienLove/Personal Character")]
    public class PersonalCharacterAsset : ScriptableObject
    {
        public PersonalCharacterDefinition definition = new PersonalCharacterDefinition();
    }

    [CreateAssetMenu(fileName = "CharacterCatalog", menuName = "AlienLove/Character Catalog")]
    public class CharacterCatalogAsset : ScriptableObject
    {
        [Tooltip("Opsional: sumber JSON TextAsset. Jika diisi dan daftar asset kosong, loader akan membaca dari JSON ini.")]
        public TextAsset jsonDataset;

        public List<CharacterAsset> clients = new List<CharacterAsset>();
        public List<CharacterAsset> candidates = new List<CharacterAsset>();
        public List<PersonalCharacterAsset> personalCharacters = new List<PersonalCharacterAsset>();
    }
}
