using UnityEngine;
using UnityEngine.UI;
public sealed partial class SharedBoss {
    MenuButton multiplayer261;
    void TitleButtons261(){
        var b=UIManager.instance.mainMenuButtons;
        if(!b.startButton||!b.optionsButton)return;
        var panel=b.startButton.transform.parent.gameObject;
        if(!multiplayer261){
            var play=(RectTransform)b.startButton.transform;
            var step=((RectTransform)b.optionsButton.transform).anchoredPosition-play.anchoredPosition;
            if(step.y>=0)return;
            multiplayer261=UnityEngine.Object.Instantiate<MenuButton>(b.startButton,play.parent,false);
            multiplayer261.name="Multiplayer";
            multiplayer261.transform.SetSiblingIndex(play.GetSiblingIndex()+1);
            var localize=multiplayer261.GetComponent("AutoLocalizeTextUI") as Behaviour;
            if(localize)localize.enabled=false;
            multiplayer261.GetComponentInChildren<Text>(true).text="Multiplayer";
            multiplayer261.buttonType=(MenuButton.MenuButtonType)2;
            // The cloned Start button carries its original Unity click handlers.
            // Remove them so this button can only open the co-op save screen.
            var clonedButton=multiplayer261.GetComponent<Button>();
            if(clonedButton){
                clonedButton.onClick=new Button.ButtonClickedEvent();
                clonedButton.onClick.AddListener(()=>{if(!menu24)Open24();});
            }
            multiplayer261.submitAction=_=>{
                if(menu24)return;
                Open24();
            };
            var rows=new MenuButton[]{b.startButton,multiplayer261,b.optionsButton,b.achievementsButton,b.extrasButton,b.quitButton};
            for(int i=0;i<rows.Length;i++){
                ((RectTransform)rows[i].transform).anchoredPosition=play.anchoredPosition+step*(.92f*i);
                var nav=rows[i].navigation;
                nav.selectOnUp=rows[(i+rows.Length-1)%rows.Length];
                nav.selectOnDown=rows[(i+1)%rows.Length];
                rows[i].navigation=nav;
            }
        }
        if(panel.activeSelf==menu24){
            panel.SetActive(!menu24);
            if(!menu24)multiplayer261.Select();
        }
    }
}
