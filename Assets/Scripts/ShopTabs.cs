using UnityEngine;
using UnityEngine.UI;

public class ShopTabs : MonoBehaviour
{
    [System.Serializable]
    public class Tab
    {
        public Button button;
        public GameObject page;
    }

    [SerializeField] private Tab[] tabs;
    [SerializeField] private int startingTab = 0;
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    void Start()
    {
        if (tabs.Length == 0) return;

        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;   // copy the loop variable (explained below)
            tabs[i].button.onClick.AddListener(() => SelectTab(index));
        }

        SelectTab(startingTab);
    }

    public void SelectTab(int index)
    {
        index = Mathf.Clamp(index, 0, tabs.Length - 1);

        for (int i = 0; i < tabs.Length; i++)
        {
            bool isSelected = (i == index);
            tabs[i].page.SetActive(isSelected);
            tabs[i].button.image.color = isSelected ? selectedColor : unselectedColor;
        }
    }
}
