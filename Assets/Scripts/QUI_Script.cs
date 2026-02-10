using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QUI_Script : MonoBehaviour
{

  public int keyboardBaseX = -650;
  public int row2OffsetX = 45;
  public int row3OffsetX = 90;     

    public GameObject BackGround_Panel;
    public Sprite Rounded_Square;
    public Sprite UISprite;

    private char[] fist_group_of_letters = {'Q','W','E','R','T','Y','U','I','O','P','Ğ','Ü'};
    private char[] second_group_of_letters = {'A','S','D','F','G','H','J','K','L','Ş','İ'};
    private char[] third_group_of_letters = {'Z','X','C','V','B','N','M','Ö','Ç','.'};

    private int current_row;
    private int current_column;

    private TextAsset textFile;
    private List<string> Selected_Word_List;

    public string Selected_Word;
    private string Typed_Word;

    public GameObject Score_Result_Text;
    private int score;
    private int guess_left;

    public GameObject GameOver_Panel;
    public Text Last_Score_Result_Text;

    private TextAsset textFile2;
    private List<string> All_Word_List;

    private string[] Colors_For_Levels = {"Congo Pink", "Peach Orange", "Pastel Yellow", "Light Green", "Dark Sky Blue", "Glossy Grape", "Thistle"};
    private int level;
    public Text Last_Word_Label;

    private Color Choosen_Color(string colorname)
    {
       Color mycolor = Color.black;

       if(colorname == "Gold")
       {
        mycolor = new Color(1f, 215f/255, 0f);
       }

       else if( colorname == "Correct Green")
       {
        mycolor = new Color(144f/255, 198f/255, 33f/255);
       }

       else if(colorname == "Correct Cyan")
       {
        mycolor = new Color(0f, 180f/255, 207f/255);
       }

       else if( colorname == "Congo Pink")
       {
        mycolor = new Color(239f/255, 134f/255, 119f/255);
       }
       else if( colorname == "Peach Orange")
       {
        mycolor = new Color(247f/255, 202f/255, 143f/255);

       }
       else if( colorname == "Pastel Yellow")
       {
        mycolor = new Color(250f/255, 242f/255, 152f/255);
       }
       else if( colorname == "Light Green")
       {
        mycolor = new Color(160f/255, 231f/255, 125f/255);

       }
       else if( colorname == "Dark Sky Blue")
       {
        mycolor = new Color(130f/255, 182f/255, 217f/255);
       }
       else if( colorname == "Glossy Grape")
       {
        mycolor = new Color(155f/255, 148f/255, 190f/255);
       }
       else if( colorname == "Thistle")
       {
        mycolor = new Color(22f/255, 193f/255, 208f/255);
       }

       return mycolor;
    }

    private void RectTransform_Values(RectTransform rec, float maxx, float maxy, float minx, float miny, int PosX, int posY, int SizeX, int SizeY){
     rec.localScale = Vector3.one;
     rec.anchorMax = new Vector2(maxx, maxy);
     rec.anchorMin = new Vector2(minx, miny);
     rec.anchoredPosition = new Vector2( PosX, posY);
     rec.sizeDelta = new Vector2(SizeX, SizeY);
    }


    private void VerticalLayoutGroup_Values(VerticalLayoutGroup vlc, int Pl, int Pr, int Pt, int Pb, int Spacing, TextAnchor Ta)
    {
           vlc.padding.left = Pl;
           vlc.padding.right = Pr;
           vlc.padding.top = Pt;
           vlc.padding.bottom = Pb;
           vlc.spacing = Spacing;
           vlc.reverseArrangement = false;
           vlc.childAlignment = Ta;
           vlc.childControlHeight = false;
           vlc.childControlWidth = false;
           vlc.childScaleHeight = false;
           vlc.childScaleWidth = false;
           vlc.childForceExpandHeight = false;
           vlc.childForceExpandWidth = false;

    }

    private void HorizontalLayoutGroup_Values(HorizontalLayoutGroup hlc, int Pl, int Pr, int Pt, int Pb, int Spacing, TextAnchor Ta)
    {
           hlc.padding.left = Pl;
           hlc.padding.right = Pr;
           hlc.padding.top = Pt;
           hlc.padding.bottom = Pb;
           hlc.spacing = Spacing;
           hlc.reverseArrangement = false;
           hlc.childAlignment = Ta;
           hlc.childControlHeight = false;
           hlc.childControlWidth = false;
           hlc.childScaleHeight = false;
           hlc.childScaleWidth = false;
           hlc.childForceExpandHeight = false;
           hlc.childForceExpandWidth = false;

    }

    private void Create_All_Rows()
    {
        GameObject AllRows = new GameObject("All Rows");
        AllRows.transform.SetParent(BackGround_Panel.transform);
        RectTransform rec_4_AllRows = AllRows.AddComponent<RectTransform>();
        RectTransform_Values(rec_4_AllRows, 0.5f, 0.5f, 0.5f, 0.5f, -540, 1111, 100, 100);

        VerticalLayoutGroup vlc_4_Allrows = AllRows.AddComponent<VerticalLayoutGroup>();
        VerticalLayoutGroup_Values(vlc_4_Allrows, 0, 0, 0, 0, 150, TextAnchor.UpperLeft);

        for (int i =0; i<6; i++)
        {
            GameObject Rows = new GameObject("Rows");
            Rows.transform.SetParent(AllRows.transform);
        RectTransform rec_4_Rows = Rows.AddComponent<RectTransform>();
        RectTransform_Values(rec_4_Rows, 0.5f, 0.5f, 0.5f, 0.5f, -540, 1111, 100, 100);

        HorizontalLayoutGroup hlc_4_rows = Rows.AddComponent<HorizontalLayoutGroup>();
        HorizontalLayoutGroup_Values(hlc_4_rows, 0, 0, 20, 0, -20, TextAnchor.UpperLeft);

        for( int j = 0; j<5; j++)
        {
            GameObject imgObject = new GameObject("Square");
            imgObject.transform.SetParent(Rows.transform);

             RectTransform rec_4_imgObject = imgObject.AddComponent<RectTransform>();
             RectTransform_Values(rec_4_imgObject, 0, 1, 0, 1, 0, 0, 250, 250);

             Image img_rs = imgObject.AddComponent<Image>();
             img_rs.sprite = Rounded_Square;

             GameObject panel = new GameObject("panel_R" + i + "_C" + j);
             panel.transform.SetParent(imgObject.transform);

             RectTransform rec_4_panel = panel.AddComponent<RectTransform>();
             RectTransform_Values(rec_4_panel, 0.5f, 0.5f, 0.5f, 0.5f, 0, 0, 175, 175);

             Image img = panel.AddComponent<Image>();
             img.color = BackGround_Panel.GetComponent<Image>().color;

             GameObject textGui = new GameObject("Text_R" + i + "_C" + j);
             textGui.transform.SetParent(panel.transform);

             RectTransform rec_4_textGui = textGui.AddComponent<RectTransform>();
             RectTransform_Values(rec_4_textGui, 1, 1, 0, 0, 0, 0, 0, 0);

             CanvasRenderer Cr_4_textGui = textGui.AddComponent<CanvasRenderer>();
             Cr_4_textGui.cullTransparentMesh = true;

             Text text = textGui.AddComponent<Text>();

             text.text = "";
             text.font = (Font)Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf");
             text.fontStyle = FontStyle.Bold;
             text.fontSize = 100;
             text.alignment = TextAnchor.MiddleCenter;
             text.color = Color.black;
        
        }
        }
    }

    private void Submit_Button_Changes(Color newcolor, string buttonText, int fontSize)
    {
        GameObject Submit_Button = GameObject.Find("Submit Button");
        var colors = Submit_Button.GetComponent<Button>().colors;
        colors.normalColor = newcolor;
        Submit_Button.GetComponent<Button>().colors = colors;

        GameObject textGui = GameObject.Find("Submit_Button_Text");
        Text text = textGui.GetComponent<Text>();
        text.text = buttonText;
        text.fontSize = fontSize;
    }

      private void Letter_Button_Changes(string Letter,Color buttoncolor, Color textcolor)
    {
        GameObject Letter_Button = GameObject.Find(Letter + "_Button");
        var colors = Letter_Button.GetComponent<Button>().colors;
        colors.normalColor = buttoncolor;
        Letter_Button.GetComponent<Button>().colors = colors;

        if(colors.normalColor != Choosen_Color("Correct Green"))
        {
            colors.normalColor = buttoncolor;
            Letter_Button.GetComponent<Button>().colors = colors;
        }

        GameObject textGui = GameObject.Find(Letter + "_Text");
        Text text = textGui.GetComponent<Text>();
        text.color = textcolor;
    
    }


         private void All_Letters_Buttons_OnClick(string letter)
       {
    if(letter == ".")
    {
        if(current_column > 0)
        {
            current_column--;
            GameObject txt = GameObject.Find(
                "Text_R" + current_row + "_C" + current_column
            );
            txt.GetComponent<Text>().text = "";
            Typed_Word = Typed_Word.Substring(0, Typed_Word.Length - 1);

             Submit_Button_Changes(Color.gray, "Submit", 80);
        }
        return;
    }

    
    if(current_column < 5)
    {
        GameObject txt = GameObject.Find(
            "Text_R" + current_row + "_C" + current_column
        );
        txt.GetComponent<Text>().text = letter;
        Typed_Word+= letter;
        current_column++;

        Submit_Button_Changes(Color.gray, "Submit", 80);

        if (current_column == 5)
{
    Submit_Button_Changes(
        Choosen_Color("Correct Cyan"),
        "Submit",
        80
    );
}

    }
       }

    private void Check_4_Correct_Letters()
    {
        for(int i = 0; i <5; i++)
        {
            GameObject panel = GameObject.Find("panel_R" + current_row + "_C" + i);
            Image img = panel.GetComponent<Image>();
            List<char> SelectedWordChars = new List<char>();
            SelectedWordChars.AddRange(Selected_Word);
            if(SelectedWordChars.Contains(Typed_Word[i]))
            {
                img.color = Choosen_Color("Gold");
                Letter_Button_Changes(Typed_Word[i].ToString(), Choosen_Color("Gold"), Color.white);
            }
            else{
                img.color = Color.gray;
                Letter_Button_Changes(Typed_Word[i].ToString(),Color.gray, Color.white);
            }

            GameObject textrow = GameObject.Find("Text_R" + current_row + "_C" + i);
            Text txtr = textrow.GetComponent<Text>();
            txtr.color = Color.white;
        }
    }

    private void BackGround_Color_Change()
    {
        BackGround_Panel.GetComponent<Image>().color = Choosen_Color(Colors_For_Levels[level]);
    }

    private void Next()
{
    level++;

    if (level >= Colors_For_Levels.Length)
        level = 0;

    BackGround_Color_Change();

    score += guess_left;
    Score_Result_Text.GetComponent<Text>().text = score.ToString();

    Destroy(GameObject.Find("All Rows"));
    Destroy(GameObject.Find("All Buttons"));

    Create_All_Rows();
    Create_All_Buttons();

    Selected_Word = Selected_Word_List[UnityEngine.Random.Range(0, Selected_Word_List.Count)];
    guess_left = 6;
}


    private void Game_Over_Panel()
    {
        GameOver_Panel.SetActive(true);
        Last_Word_Label.text = "Word: " + Selected_Word;
        Last_Score_Result_Text.text = score.ToString();
    }

    private void Chech_4_Correct_Places()
    {
        int correct_count = 0;
        for(int i = 0 ; i <5; i++)
        { if(Typed_Word[i] == Selected_Word[i])
        {
            GameObject panel = GameObject.Find("panel_R" + current_row + "_C" + i);
            Image img = panel.GetComponent<Image>();
            img.color = Choosen_Color("Correct Green");
Letter_Button_Changes(
    Typed_Word[i].ToString(),
    Choosen_Color("Correct Green"),
    Color.white
);
            correct_count++;

            GameObject textrow = GameObject.Find("Text_R" + current_row + "_C" + i);
            Text txtr = textrow.GetComponent<Text>();
            txtr.color = Color.white;
        }
    }

    if(correct_count == 5)
    {
       Next();
       current_row = 0;
    }

    else
    {
        current_row++;
        guess_left--;

        if(current_row == 6)
        {
            Game_Over_Panel();
        }
    }

    current_column = 0;
    Typed_Word = "";
    Submit_Button_Changes(Color.gray, "Submit", 80);
    }

            private void Submit_Button_OnClick()
            {

                GameObject Submit_Button = GameObject.Find("Submit Button");
                Color buttoncolor = Submit_Button.GetComponent<Button>().colors.normalColor;

                if(buttoncolor == Choosen_Color("Correct Cyan"))
                {
                      if(current_row < 6)
                {
                       Check_4_Correct_Letters();
                       Chech_4_Correct_Places();
                }
                }
              
            }


    private void Set_All_Groups(char [] group_of_letters, GameObject Group)
    {
        for( int i = 0; i< group_of_letters.Length; i++)
        {
            GameObject newButton = new GameObject(group_of_letters[i].ToString() + "_Button");
            newButton.transform.SetParent(Group.transform);

            RectTransform rec_4_newButton = newButton.AddComponent<RectTransform>();
            if(group_of_letters[i] != '.')
            {
             RectTransform_Values(rec_4_newButton, 0, 1, 0, 1, 0, 0, 90, 150);
            }
            else 
            {
                RectTransform_Values(rec_4_newButton, 0, 1, 0, 1, 0, 0, 330, 150);
            }

            CanvasRenderer Cr_4_newButton = newButton.AddComponent<CanvasRenderer>();
            Cr_4_newButton.cullTransparentMesh = true;

            Image img = newButton.AddComponent<Image>();
            img.sprite = UISprite;

            Button button = newButton.AddComponent<Button>();
            string letter = group_of_letters[i].ToString();
            button.onClick.AddListener(() => All_Letters_Buttons_OnClick(letter));

            GameObject textGui = new GameObject(group_of_letters[i].ToString() + "_Text");
            textGui.transform.SetParent(newButton.transform);

             RectTransform rec_4_textGui = textGui.AddComponent<RectTransform>();
                          RectTransform_Values(rec_4_textGui, 1, 1, 0, 0, 0, 0, 0, 0);
   
             CanvasRenderer Cr_4_textGui = textGui.AddComponent<CanvasRenderer>();
            Cr_4_textGui.cullTransparentMesh = true;

            Text text = textGui.AddComponent<Text>();

             if(group_of_letters[i] != '.')
            {
              text.text = group_of_letters[i].ToString();
            }
            else 
            {
              text.text = "←";
            }

            text.font = (Font)Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf");
            text.fontStyle = FontStyle.Bold;
            text.fontSize = 80;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.black;
        }
    }

    private void Group_Infos(GameObject Group, int PosX, int posY, char[] group_of_letters)
{
    RectTransform rec_4_Group = Group.AddComponent<RectTransform>();

    RectTransform_Values(rec_4_Group, 0.5f, 0.5f,0.5f, 0.5f,PosX, posY,0, 0);

    HorizontalLayoutGroup hlc_4_Group = Group.AddComponent<HorizontalLayoutGroup>();
    HorizontalLayoutGroup_Values(hlc_4_Group, 0, 0, 0, 0, 12, TextAnchor.MiddleCenter);

    Set_All_Groups(group_of_letters, Group);
}

    private void Create_All_Buttons()
{
    GameObject AllButtons = new GameObject("All Buttons");
    AllButtons.transform.SetParent(BackGround_Panel.transform, false);

     RectTransform rec_4_AllButtons = AllButtons.AddComponent<RectTransform>();


    rec_4_AllButtons.anchorMin = new Vector2(0.5f, 0.5f);
    rec_4_AllButtons.anchorMax = new Vector2(0.5f, 0.5f);
    rec_4_AllButtons.pivot = new Vector2(0.5f, 0.5f);
    rec_4_AllButtons.anchoredPosition = Vector2.zero;
    rec_4_AllButtons.sizeDelta = Vector2.zero;


    GameObject First_Group = new GameObject("First Group");
    First_Group.transform.SetParent(AllButtons.transform, false);
    Group_Infos(
        First_Group,
        keyboardBaseX,
        -530,
        fist_group_of_letters
    );

    GameObject Second_Group = new GameObject("Second Group");
    Second_Group.transform.SetParent(AllButtons.transform, false);
    Group_Infos(
        Second_Group,
        keyboardBaseX + row2OffsetX,
        -730,
        second_group_of_letters
    );

    GameObject Third_Group = new GameObject("Third Group");
    Third_Group.transform.SetParent(AllButtons.transform, false);
    Group_Infos(
        Third_Group,
        keyboardBaseX + row3OffsetX,
        -930,
        third_group_of_letters);

    GameObject Submit_Button = new GameObject("Submit Button");
    Submit_Button.transform.SetParent(AllButtons.transform);
    RectTransform rec_4_Submit_Button = Submit_Button.AddComponent<RectTransform>();
    RectTransform_Values(rec_4_Submit_Button, 0, 1, 0, 1, 38, -1210, 400, 170);

    CanvasRenderer Cr_4_Submit_Button = Submit_Button.AddComponent<CanvasRenderer>();
    Cr_4_Submit_Button.cullTransparentMesh = true;

    Image img = Submit_Button.AddComponent<Image>();
    img.sprite = UISprite;

    Button button = Submit_Button.AddComponent<Button>();
    var colors = button.GetComponent<Button>().colors;
    colors.normalColor = Color.gray;
    button.GetComponent<Button>().colors = colors;
    button.onClick.AddListener(() => Submit_Button_OnClick());
 

     GameObject textGui = new GameObject("Submit_Button_Text");
     textGui.transform.SetParent(Submit_Button.transform);

       RectTransform rec_4_textGui = textGui.AddComponent<RectTransform>();
    RectTransform_Values(rec_4_textGui, 1, 1, 0, 0, 0, 0, 0, 0);

      CanvasRenderer Cr_4_textGui = textGui.AddComponent<CanvasRenderer>();
    Cr_4_textGui.cullTransparentMesh = true;

     Text text = textGui.AddComponent<Text>();

            text.text = "Submit";
            text.font = (Font)Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf");
            text.fontStyle = FontStyle.Bold;
            text.fontSize = 80;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
        
}

 public void NewGame_Button_OnClick()
 {
    UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
 }

   void Start()
{

    level = 0;
    BackGround_Color_Change();

    current_row = 0;
    current_column = 0;

    level++;
    if(level == 7)
    {
        level = 0;
    }
    BackGround_Color_Change();

    Create_All_Rows();
    Create_All_Buttons();

    Typed_Word = "";
    textFile = (TextAsset)Resources.Load(("fiveletterwordswithoutsameletter"), typeof(TextAsset));
    string[] WordArray = textFile.text.Split("\r\n");
    Selected_Word_List = new List<string>();
    Selected_Word_List.AddRange(WordArray);
    Selected_Word = Selected_Word_List[UnityEngine.Random.Range(0, Selected_Word_List.Count)];

    score = 0;
    guess_left = 6;

    textFile2 = (TextAsset)Resources.Load(("fiveletterwordswithoutsameletter"), typeof(TextAsset));
    string[] WordArray2 = textFile.text.Split("\r\n");
    All_Word_List = new List<string>();
    All_Word_List.AddRange(WordArray2);

    
}


    // Update is called once per frame
    void Update()
    {
        
    }
}
