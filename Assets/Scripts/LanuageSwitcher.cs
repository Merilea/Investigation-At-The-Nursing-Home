using UnityEngine;

public class LanguageSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class NedapLunas
    {
        public GameObject model; // Reference to the specific Nedap Lunas model
        public Material englishScreenMaterial; // English material for the screen
        public Material dutchScreenMaterial; // Dutch material for the screen
    }

    public NedapLunas[] nedapLunasArray; // Array to hold all Nedap Lunas models
    public GameObject paperModel; // Reference to the 3D paper model
    public Material englishPaperMaterial; // English material for the paper
    public Material dutchPaperMaterial; // Dutch material for the paper

    private const int screenMaterialIndex = 2; // The material index for the screen

    public void SwitchToEnglish()
    {
        foreach (NedapLunas lunas in nedapLunasArray)
        {
            // Replace screen material for each Nedap Lunas model
            Material[] materials = lunas.model.GetComponent<Renderer>().materials;
            materials[screenMaterialIndex] = lunas.englishScreenMaterial; // Update the material for element 2
            lunas.model.GetComponent<Renderer>().materials = materials;
        }

        // Replace the entire material of the paper model
        paperModel.GetComponent<Renderer>().material = englishPaperMaterial;
    }

    public void SwitchToDutch()
    {
        foreach (NedapLunas lunas in nedapLunasArray)
        {
            // Replace screen material for each Nedap Lunas model
            Material[] materials = lunas.model.GetComponent<Renderer>().materials;
            materials[screenMaterialIndex] = lunas.dutchScreenMaterial; // Update the material for element 2
            lunas.model.GetComponent<Renderer>().materials = materials;
        }

        // Replace the entire material of the paper model
        paperModel.GetComponent<Renderer>().material = dutchPaperMaterial;
    }
}
