using UnityEngine;
namespace Office_Destruction
{
    public sealed partial class Office_DestructionGame
    {
        private int enemyGuidePage, enemyGuideSelection;
        private GUIStyle enemyGuideRow, enemyGuideBody;
        // Basic ranks follow OfficeDefender.Tick; story roles override those attacks.
        private static readonly string[] EnemyGuideNames = {
            "사원", "주임", "대리", "과장", "차장", "부장", "이사", "상무", "전무", "부사장", "대표 · 인간",
            "3층 · 보고서 담당", "4층 · 정신력 담당", "5층 · 책임 회피 담당",
            "운전기사 · 수행원", "수행 비서", "결재 담당", "경비견", "경비 · 몽둥이", "경비 · 권총", "경비 · 샷건", "대표 · 로봇"
        };
        private static string EnemyGuideAttack(int id)
        {
            if(id==0)return "몸통 돌진\n주황색 직선 예고 후 최대 7m를 빠르게 돌진합니다. 한 번만 충돌 피해를 주며 장애물에 막힙니다.";
            if(id==1)return "방망이 근접 공격\n손에 든 방망이를 휘둘러 2.4m 이내의 전방을 공격합니다.";
            if(id==2)return "중거리 외침\n8m 거리, 전방 90도 부채꼴로 음파를 내보냅니다.";
            if(id==3)return "거대 전화기 투척\n사람 크기의 전화기를 전방 12m로 던집니다. 전화기는 장애물에 막힙니다.";
            if(id==4)return "A4 직선 연속 투척\n같은 방향으로 종이 5장을 0.3초 간격으로 차례로 날립니다.";
            if(id==5)return "A4 부채꼴 투척\n종이 7장을 전방 70도, 최대 16m 범위로 동시에 던집니다.";
            if(id<=9)return "음파 + A4 연속 투척\n가까운 음파 공격과 직선 종이 공격을 번갈아 사용합니다.";
            switch(id)
            {
                case 10:return "몽둥이 + 음파 + A4 + 끌어당기기\n세 기본 공격을 순환하며, 멀리 있는 플레이어를 갈고리로 당깁니다.";
                case 11:return "보고서 부채꼴 투척\n종이 7장을 전방 70도 범위에 동시에 던집니다.";
                case 12:return "확산 원형 음파\n몸 주변에서 바깥으로 퍼지는 원형 음파를 발생시킵니다.";
                case 13:return "음파 + 종이 다발\n전방 음파와 종이 5장의 60도 부채꼴 공격을 번갈아 사용합니다.";
                case 14:return "근접 타격 + 밀치기\n빠르게 접근하여 때리고, 명중하면 플레이어를 밀어냅니다.";
                case 15:return "서류 다발\n종이 5장을 전방 60도 범위에 동시에 던집니다.";
                case 16:return "결재 보호막 + 서류 다발\n살아 있는 동안 같은 층의 지정 임원을 보호합니다. 종이 5장도 부채꼴로 던집니다.";
                case 17:return "빠른 추격 + 근접 공격\n플레이어에게 빠르게 접근해서 가까운 거리에서 공격합니다.";
                case 18:return "몽둥이 근접 공격\n짧은 거리의 전방 범위를 타격합니다.";
                case 19:return "권총 사격\n플레이어 방향으로 총알 한 발을 발사합니다.";
                case 20:return "장거리 샷건\n전방으로 총알 5발을 펼쳐 발사합니다.";
                default:return "광선검 · 돌진 · 플라스마 · 갈고리 · 충격파 · 미사일\n원형 충격파는 점프로, 3발 미사일은 착탄 원 밖으로 피하세요.";
            }
        }
        private static string EnemyGuideTip(int id)
        {
            if(id<=2)return "대응: 바닥의 전방 범위를 보고 옆으로 이동하거나 거리를 벌리세요.";
            if(id==3)return "대응: 주황색 직선 예고를 보고 옆으로 피하세요. 전화기가 커서 정면에서 피하기 어렵습니다.";
            if(id==4)return "대응: 첫 종이를 피한 뒤에도 같은 사선으로 돌아가지 마세요.";
            if(id==5)return "대응: 노란색 부채꼴 예고 밖으로 이동하거나 가구 뒤로 피하세요.";
            if(id<=9)return "대응: 가까울 때는 음파, 멀 때는 종이의 진행 방향을 확인하세요.";
            switch(id)
            {
                case 10:return "체력이 절반 이하가 되면 붉은 오라와 함께 이동 속도·기본 공격 범위가 50% 증가합니다.\n갈고리 예고 방향에서 옆으로 피하세요. 인간 체력 1,000 · BFG18 지급은 체력 1% 이하(10)입니다.";
                case 11:return "결재 담당을 먼저 처치해 보호막을 해제하세요. 종이 다발의 바깥쪽으로 피하세요.";
                case 12:return "결재 담당을 먼저 처치하세요. 퍼져 오는 음파는 점프로 넘거나 범위 밖으로 피하세요.";
                case 13:return "결재 담당을 먼저 처치하세요. 짧은 음파와 넓은 종이 다발을 구분해서 피하세요.";
                case 14:return "뒤로만 물러나기보다 옆으로 빠지면서 공격하세요.";
                case 15:return "한 장이 아닌 넓은 다발입니다. 전방 예고 범위 밖으로 이동하세요.";
                case 16:return "우선 처치 대상입니다. 이 적이 쓰러져야 보호받던 임원에게 피해를 줄 수 있습니다.";
                case 17:return "계속 움직이며 거리를 유지하세요. 대표층에서는 경비견 다음으로 경비가 등장합니다.";
                case 18:return "타격 직전에 거리를 벌리세요. 대표를 공격하려면 경비까지 처치해야 합니다.";
                case 19:return "사격 방향을 보고 옆으로 피하세요. 대표를 공격하려면 경비까지 처치해야 합니다.";
                case 20:return "멀리 있어도 안전하지 않습니다. 펼쳐지는 탄환의 사선을 벗어나세요.";
                default:return "로봇 체력 3,000. 보라색 ×2 보급을 주우면 20초 동안 공격력이 2배가 됩니다.\n체력 20% 이하 또는 전투 60초 생존 시 위성 버튼이 등장합니다.";
            }
        }
        private void DrawEnemyGuide()
        {
            if(enemyGuideRow==null)
            {
                enemyGuideRow=new GUIStyle(menuText){fontSize=20,alignment=TextAnchor.MiddleLeft,wordWrap=false};
                enemyGuideBody=new GUIStyle(menuText){fontSize=22,wordWrap=true};
            }
            GUI.Label(new Rect(80,212,1100,42),"직급·적 도감 · 공격과 대응 방법",menuHeading);
            GUI.Label(new Rect(80,258,1100,32),"직급은 기본 공격 기준입니다. 스토리 임원층은 별도의 역할별 공격을 사용합니다.",menuSmall);
            int pages=(EnemyGuideNames.Length+5)/6;
            enemyGuidePage=Mathf.Clamp(enemyGuidePage,0,pages-1);
            enemyGuideSelection=Mathf.Clamp(enemyGuideSelection,0,EnemyGuideNames.Length-1);
            for(int row=0;row<6;row++)
            {
                int index=enemyGuidePage*6+row;if(index>=EnemyGuideNames.Length)break;
                Rect rect=new Rect(80,304+row*46,350,40);
                Box(rect,index==enemyGuideSelection?new Color(.05f,.30f,.36f):new Color(.06f,.11f,.16f));
                if(OfficeUIInput.Button(rect,"",GUIStyle.none))enemyGuideSelection=index;
                GUI.Label(new Rect(rect.x+14,rect.y,322,40),EnemyGuideNames[index],enemyGuideRow);
            }
            Box(new Rect(458,304,742,304),Navy);
            GUI.Label(new Rect(480,319,695,44),EnemyGuideNames[enemyGuideSelection],menuHeading);
            GUI.Label(new Rect(480,374,695,100),EnemyGuideAttack(enemyGuideSelection),enemyGuideBody);
            GUI.Label(new Rect(480,488,695,108),EnemyGuideTip(enemyGuideSelection),menuText);
            if(MenuButton(new Rect(80,592,100,42),"이전")){enemyGuidePage=(enemyGuidePage+pages-1)%pages;enemyGuideSelection=enemyGuidePage*6;}
            GUI.Label(new Rect(195,598,100,32),(enemyGuidePage+1)+" / "+pages,menuText);
            if(MenuButton(new Rect(310,592,120,42),"다음")){enemyGuidePage=(enemyGuidePage+1)%pages;enemyGuideSelection=enemyGuidePage*6;}
            GUI.Label(new Rect(480,616,720,30),"스토리 후반의 적과 전투 정보가 포함되어 있습니다.",menuSmall);
            if(MenuButton(new Rect(80,640,350,30),"시작 메뉴로"))menuPage=MenuPage.Main;
        }
    }
}
