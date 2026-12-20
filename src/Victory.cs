using UnityEngine;
using System;
using System.IO;
using System.Collections;

public sealed partial class SharedBoss {
    Texture2D victoryFrame;
    internal void DiscardVictory(){
        if(victoryFrame)UnityEngine.Object.Destroy(victoryFrame);
        victoryFrame=null;
    }
    IEnumerator VictoryFrames(){
        var end=new WaitForEndOfFrame();
        while(true){
            yield return new WaitForSecondsRealtime(1.25f);
            if(!capture23||!run23||arena23!=Room22){DiscardVictory();continue;}
            if(!Same||book||MenuActive()||!ActiveFight()||rehearsal22)continue;
            yield return end;
            if(run23&&capture23&&Same&&Room22==arena23&&!book&&!MenuActive())SampleVictory();
        }
    }
    void SampleVictory(){
        Texture2D shot=null;
        try{
            shot=ScreenCapture.CaptureScreenshotAsTexture();
            if(!shot)return;
            int light=0,dark=0;
            for(int y=1;y<=8;y++)for(int x=1;x<=12;x++){
                float value=shot.GetPixel(x*shot.width/13,y*shot.height/9).grayscale;
                if(value>.85f)light++;
                if(value<.035f)dark++;
            }
            if(light>40||dark>86)return;
            DiscardVictory();victoryFrame=shot;shot=null;
        }catch(Exception e){capture23=false;LogError(e.Message);}
        finally{if(shot)UnityEngine.Object.Destroy(shot);}
    }
    void SaveVictory(){
        if(!victoryFrame)return;
        try{
            string folder=Path.Combine(Application.persistentDataPath,"Nailmates","Victories");
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder,"Victory-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".png"),victoryFrame.EncodeToPNG());
        }catch(Exception e){LogError(e.Message);Tell("Could not save victory image");}
        finally{DiscardVictory();}
    }
}
