using UnityEngine;
public sealed partial class SharedBoss {
    Camera camera27;
    float zoom27=1,pan27,oldZoom27,appliedZoom27,help27;
    Vector3 oldPosition27,appliedPosition27;
    int frame27,pose27;
    internal void ResetCamera27(){
        if(camera27){
            if(camera27.transform.position==appliedPosition27)camera27.transform.position=oldPosition27;
            if(camera27.orthographic&&Mathf.Approximately(camera27.orthographicSize,appliedZoom27))camera27.orthographicSize=oldZoom27;
        }
        camera27=null;
    }
    internal void Camera27(){
        if(!photo||!Same||!Camera.main||MenuActive())return;
        camera27=Camera.main;
        oldZoom27=camera27.orthographicSize;
        oldPosition27=camera27.transform.position;
        appliedZoom27=oldZoom27/zoom27;
        if(camera27.orthographic)camera27.orthographicSize=appliedZoom27;
        appliedPosition27=oldPosition27+Vector3.right*pan27;
        if(!camera27.orthographic)appliedPosition27+=camera27.transform.forward*((zoom27-1)*3);
        camera27.transform.position=appliedPosition27;
    }
    void PhotoInput27(){
        if(Input.GetKeyDown(KeyCode.PageUp))zoom27=Mathf.Min(1.7f,zoom27+.1f);
        if(Input.GetKeyDown(KeyCode.PageDown))zoom27=Mathf.Max(.8f,zoom27-.1f);
        if(Input.GetKeyDown(KeyCode.Home))pan27=Mathf.Max(-4,pan27-.5f);
        if(Input.GetKeyDown(KeyCode.End))pan27=Mathf.Min(4,pan27+.5f);
        if(Input.GetKeyDown(KeyCode.F))frame27=(frame27+1)%3;
        if(Input.GetKeyDown(KeyCode.H))help27=Now+4;
        if(Input.GetKeyDown(KeyCode.V)&&peerPhoto&&Still()&&!InBossRoom()){
            int[] poses={1,2,4,0};int id=poses[pose27++%poses.Length];
            ChangePose(id);SocialSend("portrait27|"+id);
        }
    }
    void Frame27(){
        float s=Scale261;
        if(frame27!=2){
            foreach(int d in new[]{-1,1}){
                float height=Screen.height*.09f;
                GUI.DrawTexture(new Rect(0,d<0?0:Screen.height-height,Screen.width,height),Texture2D.blackTexture);
                if(frame27==0)Ornament261(new Vector2(Screen.width/2,d<0?height*.58f:Screen.height-height*.58f),s);
            }
        }
        if(Now<help27){
            Label(new Rect(0,Screen.height*.14f,Screen.width,30*s),"PgUp / PgDn   Zoom     Home / End   Pan     F   Frame",16*s,Color.white);
            Label(new Rect(0,Screen.height*.2f,Screen.width,30*s),"V   Pose together     H   Help     "+KeyText(keys19[9])+"   Capture",16*s,Color.white);
        }
    }
}
