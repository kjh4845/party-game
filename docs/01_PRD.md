# Project Hotfix 제품 요구사항 문서 (PRD)

## 0. 문서 정보

| 항목 | 내용 |
|---|---|
| 문서명 | Product Requirements Document |
| 프로젝트명 | `Project Hotfix` (가칭) |
| 문서 버전 | 1.8.0 Product Baseline + 2026-09-04 Action Presentation Addendum |
| 기준일 | 2026-09-05 |
| 개발 형태 | 솔로 개발, 고정 출시일 없음 |
| 현재 목표 | `Alpha = Vertical Slice` |
| 후속 문서 | `docs/02_SRS.md`, `docs/ROADMAP_STEAM.md`(작업 순서, 이 문서보다 최근 결정이 우선) |
| 연계 문서 | `docs/PATCH_DESIGN.md`, `docs/UI_UX_FLOW.md`, `docs/CHARACTER_TECHNICAL_SPEC.md`, `docs/MAP_DESIGN_GUIDE.md`, `docs/WEAPON_DESIGN.md` |

이 문서는 제품이 무엇인지, Alpha에서 무엇을 완성하는지, 무엇을 만들지 않는지를 정하는
최상위 기준선이다. 하위 문서는 이 범위를 구체화할 수 있지만 다른 제품을 만들 수 없다.

### 2026-10-30 펀치 중 몸 묶임·옆뒤로 빠지기 결정

- 펀치를 뻗고 있는 동안 몸은 시선(상대) 쪽으로 초당 최대 90°까지만 돈다. 펀치를 시작할 때 몸이 향하던 방향에서
  출발하며, 카메라 시선은 그대로 자유롭게 돈다. 펀치가 끝나면 평소처럼 바로 시선을 따라간다. 연타하는 동안에는 거의 항상
  펀치 중이므로 몸이 내내 천천히 돈다(시제품: 연타하는 쪽은 99~100% 시간이 펀치 중).
- 펀치를 뻗고 있는 동안 걷기·달리기 속도는 절반이 된다.
  예외로, 달리는 중에 다른 펀치 없이 낸 한 방은 그 펀치가 끝날 때까지 달리던 속도를 유지해 몸째 부딪힌다. 그 사이 다른
  손 펀치를 누르면 그때부터 절반이 된다(사용자 선택 B: 절반 속도를 그대로 두면 달리기 펀치가 미는 거리가 0.83 m에서
  0.32 m로 걷기 펀치와 같아졌다). 시제품 비교(누르는 거리 0.45~0.95 m × 양손 12번, 맞은 경우 평균 밀린 거리): 제자리
  4/12·0.21 m, 걸어오며 6/12·0.33 m(이 규칙 전 8/12·0.83 m), 달려오며 9/12·0.83 m(몸이 부딪히면 2.2 m, 이 규칙 전과
  같음). 달려서 쫓는 상대의 이 한 방 때문에 물러나는 쪽이 10초에 5~6대 맞게 됐지만(예외 전 2대 안팎) 4판 모두 기절하지
  않았다.
- 바짝 붙었을 때의 훅은 몸 정면에 있는 상대에게만 나간다. 펀치를 시작할 때 상대가 몸 정면에서 20°를 넘으면 줄기
  시작해 35° 이상이면 훅이 아닌 기본 펀치가 나간다(시제품: 옆으로 도는 사람이 맞은 33대 중 27대가 0.36 m 안의 훅이었고
  정면에서 최대 약 45° 벗어나 있어도 맞았다).
- 연달아 세 번째로 맞았을 때의 밀어내기는 최소 4.0 m/s다(2.6 m/s에서 올림). 가슴에 맞으면 원래 약 5 m/s로 밀려
  1.8 m 떨어지지만, 위팔에 비스듬히 맞으면 2.6 m/s만 받아 0.8 m에서 멈추고 때린 쪽이 바로 다시 걸어 들어왔다. 4.0 m/s로
  밀린 사람이 넘어진 경우는 12판에서 없었다.
- 배경(10/29 이후 남은 과제 "옆으로 피해 빠져나가기"를 사용자가 B안·훅 제한·밀어내기 보강·이동 감속 순서로
  골랐다): 위 규칙 전에는 0.1초마다 연타하며 따라붙는 상대에게 옆으로 돌거나 대각선 뒤로 걸어도 가만히 서 있을 때와
  비슷하게 맞았다(10초에 9.5대, 4판 중 3~4판 기절). 뒤로 물러나기만 통했다.
- 결과(시제품 봇 측정, 공격자는 상대를 정확히 바라보고 0.75 m 안에서만 연타, 4판×10초): 대각선 뒤로 걷기는 걸어서 쫓는
  상대에게 7.8대에서 1.8대, 달려서 쫓는 상대에게 9.5대(3판 기절)에서 2.0대(기절 없음)로 줄었다. 뒤로 걷기는 달려서 쫓는
  상대에게 5.8대에서 1.8대가 됐다(달려서 쫓는 경우는 위 달리기 첫 방 예외 전 값이며, 예외 뒤 5~6대). 제자리에서
  옆으로 원을 그리며 도는 것은 거리가 벌어지지 않아 탈출이 아니며 오히려 더 맞았다(8대 안팎에서 10대 안팎, 4판 모두
  기절). 즉 피하기는 옆과 뒤가 섞인 움직임이다. 옆으로 돌면서 맞받아치면 연타만
  하는 상대를 이기는 쪽이 됐다(멀어져도 계속 누르는 봇 기준).
- 남은 확인: 연타 중 몸이 늦게 돌고 느리게 걷는 느낌은 플레이로 본다. 바짝 붙은 연타(기절로 가는 길)와 뛰어다니며
  한 대씩 치기(크게 밀어내는 길)가 함께 어울리는지, 즉 서로 다른 방식끼리 맞붙였을 때 한쪽이 늘 이기지 않는지는 아직
  측정하지 않았다. 걸어 들어가며 치는 첫 방도 달리기 첫 방처럼 몸을 싣게 할지는 정하지 않았다.

### 2026-10-29~30 싸움 흐름·점프 발차기·달리기 입력 결정

- 바짝 붙어 누르면(두 몸 사이 0.36 m에서 0.30 m로 갈수록) 몸 펀치가 가슴 높이의 짧은 훅으로 바뀐다. 기본 펀치는 그
  거리에서 주먹이 몸 옆을 지나쳐 빗나갔다(시제품: 서 있는 상대를 계속 때리면 훅 없이는 10초에 3번, 훅이 있으면 27번
  맞음). 훅은 팔에 먼저 막혀 다가가는 속도가 낮게 나오므로 최소 0.8배 세기로 치고 1.3배 멀리 민다(사용자: "한손으로
  때리는건 0.8이 좋은 것 같은데"). 2026-10-30부터 몸 정면에서 35° 넘게 벗어난 상대에게는 훅이 나가지 않는다(위 결정).
- 한 사람이 받아치지 못하고 0.8초 안에 연달아 세 번째로 맞으면, 때린 쪽 반대 방향으로 최소 2.6 m/s(2026-10-30에 4.0 m/s로 올림)로 밀려나 싸움에서
  빠져나오고 연속 횟수는 0이 된다(사용자: "계속 싸움 안에 갇혀 있는 건 좀 별론데"). 그 뒤 0.4초 동안은 그 사람에게
  어떤 펀치도 맞지 않는다(이미 날아오던 반대 손 펀치가 바로 다음 연속을 시작했다). 맞는 쪽이 한 대라도 맞히면 상대의 연속
  횟수가 0이 된다. 같은 날 시험한 "팔끼리 부딪히면 서로 밀어내기"는 박자가 맞을 때 어색하게 보여 기각했다(사용자:
  "차라리 운인 편이 더 재밌겠는데").
- 끊기: 서 있는 사람이 맞으면, 뻗은 지 0.13초가 안 된 자기 펀치는 취소된다. 점프 중에 낸 공격은 끊기지 않는다.
- 흐물: 맞을 때마다 팔·머리(몸통은 절반)의 힘이 잠깐 빠져 흔들린다. 세기에 따라 0.35~0.6만큼 빠지고 초당 2.5씩
  돌아오며, 뻗고 있는 팔은 빠지지 않는다.
- 운 펀치: 쓰러뜨리지 않은 점수 펀치는 7% 확률로 상대를 굴러 날아가게 한다(3.4 m/s, 위로 1.8 m/s). 이 구르기는 Down이
  아니며 확률은 같은 입력이면 다시 돌려도 같게 나온다.
- 맞불: 두 사람이 0.06초 안에 서로 맞히면 둘 다 2 m/s로 떨어지며 크게 흔들린다. 0.03초로 좁혀도 둘 다 연타할 때 3판
  16번에서 13번으로만 줄어서(쿨다운 때문에 박자가 맞아 대부분 2프레임 안에 겹침) 0.06초를 유지한다.
- 점프 발차기(사용자 선택: 1점+크게 밀기): 서서 점프한 공중에서 좌·우 어느 버튼을 눌러도 같은 두 발 차기가 나간다. 몸이
  앞으로 1.6 m/s 튀어 나가며 두 다리를 엉덩이 높이로 쭉 펴고 상체를 35° 뒤로 젖힌다. 발이 0.24초 안에(맞으면 0.08초 뒤,
  땅에 닿으면 즉시) 다시 몸 밑으로 내려와 서서 착지한다. 발에 맞은 상대는 1점을 받고 3 m/s로 밀리며 크게 흔들리고 뻗던
  펀치가 끊긴다. 점수가 기준에 닿으면 이 발차기로도 쓰러진다. 시제품 측정: 0.35~0.65 m에서 맞고 0.8 m는 닿지 않으며,
  약 1.1 m 밀어낸다. 연타하는 상대에게 공중 펀치로 받아치면 3판 모두 졌고, 발차기로는 1승 1패 1무였다(27번 중 26번
  맞음, 너무 잘 맞는지는 플레이로 본다). 같은 날 리뷰("다리가 꺾여서 떨어진다")로 다리를 엉덩이를 축으로 편 채 휘두르게
  바꿔 무릎이 최대 103°에서 53°로, 착지 때 상체 기울기가 약 32°에서 2°로 줄었다.
- 달리기 입력(2026-10-20 "Sprint 중 손 입력은 Dropkick만"을 대체): 땅에서 달리는 중에 누르면 걸을 때와 같은 펀치·잡기다
  (Shift로 쫓다가 누르면 원치 않는 드롭킥이 나갔다). 달리다가 점프(Space)한 공중에서 누를 때만 Dropkick이 나가고, 누른 손
  쪽으로 돌아 날아간다(시제품: 왼쪽 -94°, 오른쪽 82°). 점프 없이 부딪혀 발이 잠깐 뜬 것은 점프로 치지 않는다(쫓기 6판 중
  1판에서 원치 않는 드롭킥이 나갔다). 공중 드롭킥은 점프하며 올라가던 속도에 1 m/s를 더해(1.2~2.4 m/s) 땅 드롭킥보다 높이
  난다(몸 높이 0.79 m 대 0.60 m). 달리며 때리는 펀치는 0.65~0.95 m에서 누르면 맞고(걷기 0.55~0.85 m) 0.45~0.55 m는 너무
  가까워 빗나간다. 걷기와 달리기 모두 12번 중 8~9번 맞으며, 몸이 같이 부딪혀 대체로 1.5배쯤 더 민다(2026-10-30 재측정: 평균은 걷기·달리기
  모두 0.83 m로 같았고 둘 다 몸이 부딪히면 2 m 넘게 밀었다. 1.5배는 맞지 않는다).
- 기상 정렬이 목표와 반대쪽으로 굴러 90° 넘게 어긋난 채 1초 멈추면, 지금 누운 방향에서 다시 정렬을 시작한다(공중
  드롭킥을 찬 쪽이 목표에서 173° 어긋난 채 끝까지 누워 있었다).

### 2026-10-28 3인칭 카메라·마우스 시선·누르는 즉시 펀치 결정

- 카메라를 공용 고정 구도에서 플레이어별 3인칭(TPS)으로 바꾼다(사용자 결정: "마우스로 바라보게 하고 움직이게
  하자, tps 전투가 좋을 것 같다"). 마우스로 시선(좌우·위아래)을 돌리고, 캐릭터 몸은 항상 시선의 좌우 방향을
  바라본다(벽을 잡고 있을 때만 벽을 본다). `WASD`는 시선 기준으로 움직이며 옆·뒤로 걸어도 시선 방향을 유지한다.
  PRD 4.1의 "공용 카메라 화면 축 기준 이동과 이동 방향 자동 회전, 플레이어별 Camera 회전 없음", PRD 4.6 공용
  카메라와 SRS-PHYS-001·SRS-CAM-001~003은 이 결정으로 대체한다. 관전자·탈락자 카메라와 네트워크로 시선을 보내는
  방식은 아직 정하지 않았다.
- 카메라는 캐릭터 오른쪽 어깨 너머, 머리 높이 위에서 본다(시제품 거리 2.2 m, 어깨 쪽 0.32 m, 발에서 0.95 m).
  캐릭터와 카메라 사이에 벽·바닥·다른 플레이어 등 무엇이 오든 그 앞으로 바로 당겨져 캐릭터가 항상 보이고,
  가린 것이 없어지면 천천히 원래 거리로 돌아간다. 어깨 쪽으로 비켜 서는 거리도 캐릭터 머리에서 검사해 벽 너머로
  나가지 않는다.
- 몸이 시선을 따라가는 정도(시제품 측정): 마우스를 4틱에 걸쳐 90° 돌리면 멈춘 뒤 약 0.27초 안에 3° 이내로 맞고,
  360°/s로 계속 돌릴 때 평균 5°, 90°/s에서 2° 이내로 따라간다. 기존 상대 바라보기 회전으로는 360°/s에서 66°
  뒤처졌다. 회전 감쇠는 가벼운 몸통 뿌리 하나가 아니라 몸 전체의 회전 속도로 잰다(뿌리 속도로 감쇠를 키우면
  매 틱 ±35°씩 떨렸다).
- 펀치는 버튼을 누르는 순간 나간다(사용자: "펀치를 막 때려야 되는데 안 나간다"). 0.15초 넘게 누르고 있으면 뻗던
  손이 그대로 잡기로 바뀐다. 펀치 중에 다시 누르면 그 펀치의 타격 구간이 끝나는 즉시 다음 펀치가 나가서 같은 손으로
  초당 약 4번 칠 수 있다. 발이 바닥에 있든 턱 위나 공중에 있든 나가고, 벽에 매달린 동안에만 누르면 잡기다. 이전에는
  짧게 눌렀다 뗄 때 나갔고, 몸 높이가 0.065 m를 넘으면(벽 위) 공중으로 판정해 아무것도 나가지 않았다. 공중
  발차기는 아직 없어 공중 클릭도 펀치다(2026-10-30 대체: 공중 클릭은 점프 발차기, 달리기 점프에서는 Dropkick).
- 옆·대각선·뒤로 걸을 때 보폭을 줄이지 않는다(기존 시제품은 몸 방향과 다른 이동에서 보폭을 0.65배로 줄여 발이
  미끄러졌다).
- 달리기 팔 모양(같은 날 리뷰: 3인칭 뒤에서 보면 "팔이 W 모양"): 팔꿈치가 74~84°로 굽은 채 위팔이 옆으로 12~22°
  벌어지고 뒤로 50°·앞으로 20°만 흔들려, 뒤로 간 팔뚝이 들리며 W자로 보였다. 팔꿈치는 기본 45°에 팔이 앞으로 올 때
  20°를 더 굽히고, 위팔은 몸 쪽으로 10° 붙이고, 흔들림을 앞쪽으로 12° 옮겼다. 측정: 위팔 뒤 36°~앞 33°, 옆 1~11°,
  팔꿈치 27~61°. 2026-10-20에 정한 "달리기는 팔을 굽혀 앞뒤로 흔든다"는 그대로다.
  2026-10-29 리뷰("뒤로도 팔꿈치를 굽힌 상태에서 뒤로도 팔이 가야", "뒷 각도는 R2", 앞으로 가는 각도는 줄여 10° 선택)로
  다시 바꿨다: 팔꿈치 기본 55°에 앞으로 올 때 10°, 뒤로 갈 때 35°를 더 굽히고, 흔들림 45° 중 앞쪽은 55%만, 앞쪽 치우침은
  2°다. 측정(달리기): 위팔 뒤 51°~앞 10°.
- 엉덩이 아랫단 피부(2026-10-29 리뷰: 3인칭 뒤에서 보면 다리를 뒤로 찰 때 몸통 모서리째 딸려 나옴): r46 메시가
  엉덩이 보조 뼈 HipDeform_L/R(시제품이 허벅지 회전의 1/4만 따라 돌림)에 가중치를 주지 않아, 관절(0.18 m) 위
  엉덩이까지 허벅지를 그대로 따라 돌았다. 다리는 가랑이 높이(0.20 m)까지 허벅지를 그대로 따르고, 그 위 0.20~0.30 m
  엉덩이 띠는 HipDeform을 따르며, 한가운데 이음매 0.04 m 안은 골반에 남긴다(빌드 `R43_HIP_HELPER=.12,.20,.20,.30,.04`).
  가랑이 아래까지 엉덩이 띠에 넣은 안(H1)은 엉덩이는 가장 안정했지만 허벅지 윗부분이 서 있는 채 아랫부분만 돌아
  다리가 ㄱ자로 꺾여(허벅지 뼈와 최대 44°) 기각했다. 채택안 측정(달리기): 허벅지 윗부분 어긋남 최대 4°(이전 3°),
  엉덩이 뒤쪽 출렁임 중앙값 3→2 cm(최대 4 cm 그대로). 더 줄이려면 가랑이를 깊게 하거나 엉덩이 보정 형태가 필요하다.
- 어깨 앞 주름(2026-10-29 리뷰: 달릴 때 팔이 앞으로 가면 어깨에서 팔로 떨어지는 앞쪽이 꺾임). 원인 확인: 보정을 끄면
  더 날카로워지고(보정 과다 아님), 오늘 이전 달리기 팔에도 있었으며, 쇄골을 같이 움직이면 더 나빠지고, 메시 둥글게·관절
  위치·가중치 경계 조정은 효과가 없거나 다른 주름을 만들었다. 팔 뿌리가 관절 3 cm 뒤부터 통째로 돌아 굽힘이 겨드랑이 앞
  좁은 띠에 몰리는 스키닝 구조의 한계이고, 달리기 앞쪽 흔들림 자세에 보정이 없었다. 해결(M3): 어깨 보정 기준 자세에
  앞 20°·35°를 더하고, 앞·옆 자세 보정에만 접힌 골을 매끄럽게 메우는 단계를 넣었다(주름 둘레 16칸에 걸쳐 서서히,
  점마다 최대 12 mm). 서 있을 때·팔이 뒤로 갈 때는 바뀌지 않는다. 측정(서 있을 때보다 25° 넘게 더 꺾인 모서리 수):
  달리기 왼쪽 p90 63→33·최대 90→34, 오른쪽 p90 101→49·최대 111→53, 걷기는 거의 같음(최대 7→11 / 21→13).
- 펀치 칠 때 다리(2026-10-29 리뷰: 3인칭에서 펀치마다 다리가 비틀리며 뒤로 빠져 보임 — 원래부터 같았고, 상체 비틀림의
  0.32를 골반이 따라 돌고 준비 동작에 골반이 1.2 cm 내려앉으며 몸이 앞으로 밀렸기 때문). 플레이 장면에서는 골반이 비틀림의
  0.10만 따라 돌고(빠진 몫은 척추가 맡아 상체 비틀림은 그대로), 내려앉지 않으며, 앞으로 밀기는 절반, 상체 숙임은 1.2배다
  (사용자 선택 '섞음 B'). 측정: 골반 비틀림 연타 최대 7.6°→2.4°, 내려앉음 1.2→0 cm, 0.32~0.55 m 양손 모두 맞음.
  검토용 메뉴 장면과 캡처는 기존 값 그대로다.
- 가랑이 폭과 다리 모양(2026-10-29 리뷰: 가랑이가 너무 넓어 보이고, 앞에서 보면 다리가 살짝 O자). 가랑이 아치를 좁혀(N12)
  바닥에서 두 다리 사이가 16.0→12.7 cm, 다리 뼈는 가운데서 0.127 m다. 뼈는 곧은데 피부가 무릎 높이에서 바깥으로 휘어
  있어, 뼈는 두고 다리 피부만 안쪽으로 옮겼다: 무릎 위(0.11 m)까지 다리 양쪽 가장자리를 1.6 cm 안으로, 안쪽 선은
  가랑이(0.19 m)까지, 바깥 선은 허리(0.42 m)까지 서서히 되돌린다(빌드 `LEG_TOE_IN=.016,.11,.19,.42`,
  `R43_LEG_X=.127`). 바깥 선도 가랑이에서 되돌린 안(T5)은 엉덩이 옆이 0.9 cm 튀어나와 바꿨고, 대신 엉덩이 옆이 가랑이
  높이에서 한쪽 1.4 cm 좁아졌다. 측정(무릎 높이 휜 정도, 서 있기 / 걷기 중앙값 / 달리기 중앙값·최대): 0.3 / 2.7 /
  7.0·11.1 mm, 이전 2.7 / 6.2 / 8.2·15.6 mm.
- 직접 해 보는 장면: `Assets/ProjectHotfix/Scenes/FightTest`·`ClimbTest_LowWall`·`ClimbTest_HighWall`. 검토용
  메뉴 장면과 캡처 테스트는 기존 고정 카메라와 떼면 나가는 펀치를 그대로 쓴다.

### 2026-10-26 r46 벽 오르기 결정

- 벽은 보정 없이 플레이어가 직접 오른다. 서 있거나 공중에서 앞쪽 벽면(발 기준 0.3 m 이상)을 잡으면
  매달리고, 몸은 쓰러진 사람을 들어 올리는 힘을 거꾸로 써서 잡은 손 쪽으로 끌려 올라간다. 매달린 채
  `Space`를 누르면 무릎을 웅크렸다 펴며 위로 뛰고(시제품 3.2 m/s), 플레이어가 잡기 버튼을 놓았다가 다시
  눌러 더 높은 곳을 잡는다. 뛰어오르는 동안에는 손이 벽에서 살짝 떨어져 있다가 점프 꼭대기에서 잡는다.
  벽 점프 횟수 제한은 아직 없다(나중에 추가).
- 꼭대기 0.15 m 안을 잡고 있을 때 `Space`를 누르면 꼭대기를 넘는 점프가 된다. 판정은 누르는 순간에
  하고, 위로는 지금 높이에서 꼭대기 +0.17 m까지 오를 만큼(최소 3.2 m/s), 안쪽으로는 벽 쪽 이동 입력에
  비례해 최대 1.4 m/s(입력 절반 이상이면 최대)를 0.2초 동안 준다. 올라서려면 플레이어가 손을 놓고 벽 쪽으로
  움직여야 한다. 시제품에서 손 놓기는 `Space` 뒤 낮은 턱 약 0.18초·1.6 m 벽 약 0.28초 안이면 되고, 이동
  입력은 약 0.2초 안에 시작해야 한다.
- 손으로 몸을 넘겨 주는 동작은 모두 기각했다(2026-10-17~26: 미끄러져 올라가는 보정, 한 번 누르면 한 칸 오르기,
  팔꿈치를 접고 매달리는 자세, 시소처럼 넘어가기, 배로 굴러 넘어간 뒤 엎드려 일어나기). 벽 점프의
  웅크림→폄→다시 굽힘 다리 동작은 사용자 승인 동작이라 유지한다.
- 시제품 확인: 0.55 m 턱은 바로 넘어 약 2.2초에 올라서고, 1.6 m 벽은 벽 점프를 서너 번 이어 간 뒤 꼭대기를 넘어 약 4.8초에
  올라선다. 직접 해 보는 장면은 `Assets/ProjectHotfix/Scenes/ClimbTest_LowWall`·`ClimbTest_HighWall`이다.
  점프 속도·넘기 판정 거리·입력 시간 창은 Alpha tuning 값이다.

### 2026-10-24 r46 누운 상대 때리기 결정

- 기절해 누워 있는 상대는 따로 입력 없이 평소 펀치로 때릴 수 있다. 앞쪽 약 0.8 m 안에 누운 몸이 있으면
  펀치를 누르는 순간 허리를 숙이고(시제품 상체 약 45°, 펀치 뻗기 전 약 0.1초 안에) 팔을 아래로 내려
  가장 가까운 몸통(없으면 가장 가까운 부위)을 친다. 맞으면 서 있는 상대를 칠 때처럼 히트스톱·이펙트·소리가
  나고(번쩍임은 약하게, 화면 흔들림 없음) 맞은 부위가 크게 들썩이고 멀수록 약하게 따라 튀어 오르며(옆으로는
  밀지 않는다. 튀어 오른 몸이 옆으로 미끄러져 한두 대 만에 손이 닿지 않았다), 손발과 머리가 짧게 움찔(약
  0.1초 몸 쪽 위로 움츠렸다가 약 0.2초에 걸쳐 다시 풀어짐)한다. 움찔은 관절 힘이 아니라 바깥 힘이라
  기절한 몸이 완전히 풀어져 있다는 2026-10-17 결정은 그대로다. 위에서 내리칠 때는 팔뚝 아래쪽이 닿아도
  맞은 것으로 본다. 처음에는 일어나는 중인 몸처럼 절반 힘에 작은 이펙트·소리만 주었으나 때리는 맛이 없어
  바꿨다(2026-10-24 확인). 점수·Down 누적·콤보·다시 쓰러짐은 없다(일어나는 중인 몸을 칠 때와
  같은 규칙, 2026-10-21 결정). 일어나기 시작한 몸에는 숙이지 않고 서 있는 높이로 친다. 시제품
  확인(가슴 옆·머리 쪽·엉덩이 옆에서 좌우 4번씩, 12번): 8번 맞고(맞을 때마다 누운 자세가 바뀌어
  실행마다 다르다) 하나도 세지 않았다. 숙여서 치는 동안 다리가 누운 몸에 닿으면 미는 사람을 떼어 낼 때처럼
  튕겨 내지 않고 몸 쪽으로 가는 움직임만 멈춘다(시제품 확인: 펀치마다 다리가 누운 몸 종아리에 박혔다 튕겨
  나가 두 몸이 떨렸다. 공격자 흔들림 약 40% 감소). 숙이는 깊이·범위는 Alpha tuning 값이다.

### 2026-10-22 r46 던지기 거리·쓰러진 몸 충돌 모양·부위별 잡기 결정

- 잡은 대상 던지기는 링아웃을 맵 가장자리 근처에서 마무리하는 동작이다. 들고 가는 동안 빠져나가거나 끼어드는 과정이 남도록,
  평지에서 멀리 날려 보내지 않는다. 시제품 기본값은 던질 때 더하는 속도 3 m/s(기존 4.5 m/s)이고, 몸통을 잡아 머리 위로 든 채
  제자리에서 던지면 놓은 지점에서 약 1.8 m(기존 약 2.6 m) 날아간다. 던지는 사람이 움직이고 있으면 그 속도가 더해진다. 맵이
  나온 뒤 다시 정하는 Alpha tuning 값이다.
- 쓰러진 몸(기절·기상 중)의 충돌 모양은 보이는 몸(피부)에 맞춘다. 주먹·발·몸이 쓰러진 몸의 피부 안으로 파고들어 보이면 안
  된다. 몸통은 앞뒤 두께를 그대로 두고 옆 폭만 피부에 맞추며(누운 높이는 변하지 않는다), 골반·머리 정수리·허벅지·종아리도
  피부에 맞춘다. 시제품 기준 피부와 충돌 모양의 틈은 상위 10%가 4.9 cm에서 2.6 cm로, 쓰러진 몸을 친 주먹이 파고드는 깊이는
  약 5 cm에서 2 cm 이하로 줄었다. 일어나는 애니메이션이 재생되는 짧은 구간(약 0.6초)은 보이는 몸과 충돌 몸이 달라 주먹이 아직
  파고들 수 있다(후속 과제).
- 쓰러진 몸은 어느 부위(몸통·머리·팔·다리)를 잡아도 들어 올려 던질 수 있어야 한다. 잡히는 시점과 던진 거리는 잡은 부위에 따라
  다르다(시제품: 몸통 약 1.8 m, 다리 약 1.6 m, 머리 약 0.9 m, 한 손으로 팔 약 0.6 m). 들고 있는 동안 기절 시간이 끝나면 지금처럼
  버둥거려 빠져나간다. 손을 놓은 직후 0.4초 동안은 던진 사람을 쓰러진 몸에서 떼어 내지 않는다(던진 몸이 아직 머리 위에 있다).
- 서 있는 캐릭터가 기절해 누운 몸을 걷거나 뛰어 밀 때 두 몸 사이에 보이지 않는 벽이 있으면 안 된다. 피부끼리 닿아 보이고
  (보이는 틈 약 1 cm 이하), 실제로 닿은 부위만 밀며, 어느 방향에서 밀든 어떤 자세로 누워 있든 같은 느낌이어야 한다(2026-10-21
  결정의 "아주 조금씩 밀린다"를 대체). 기존 시제품은 충돌 모양 바깥 5 cm에서 서 있는 사람을 되밀고 그때마다 밀려남 상태(걷는
  힘 30%)로 만들어, 6~8 cm 허공에서 멈추고 몸은 거의 밀리지 않았다. 시제품은 두 캐릭터의 피부를 직접 비교해 떼어 놓고(밀려남
  상태 없음), 피부보다 약 5 cm 큰 서 있는 몸통 원통 대신 다리 피부 안쪽의 작은 상자가 누운 몸과 부딪친다. 시제품 확인(누운
  자세 5종 × 방향 8개 × 걷기·달리기): 누운 몸이 밀린 거리는 걷기 11~42 cm·달리기 11~40 cm(약 2초 밀기, 기존 4~52 cm), 밀면서
  2 cm 넘는 틈이 오래 남은 경우는 걷기 40가지 중 7(기존 26)·달리기 3(기존 23)이다. 1 cm 넘게 파고드는 경우가 걷기 2가지(처음
  닿는 순간, 최대 1.3 cm)·달리기 8가지(최대 3 cm: 엎드린 등을 누르는 손, 누운 팔 위로 지나는 엉덩이) 남아 있다(후속 과제).
  미는 사람의 자세도 같은 기준이다. 누운 몸에 막혀도 미는 사람의 상체가 뒤로 접히면 안 되고 몸 쪽으로 살짝 기대어
  보여야 한다(2026-10-23 확인: 머리가 골반보다 약 7 cm 뒤로 처져 접혀 보였다). 시제품은 떼어 놓는
  힘을 상체가 아니라 엉덩이(루트)에만 주되 몸 전체 운동량의 75%로 계산하고, 누운 몸 쪽으로 미는 걷는 힘을
  8 m/s²로 줄인다. 확인(80가지): 머리가 골반보다 평균 약 2 cm 앞(기존 약 7 cm 뒤), 1 cm 넘게
  파고드는 경우 걷기 1가지(최대 1.8 cm)·달리기 12가지(최대 2.7 cm), 누운 몸이 밀린 거리 걷기
  12~44 cm·달리기 7~47 cm. 엉덩이 몫만큼만 떼어 놓으면 상체 무게에 끌려 다리가 파고들었고(달리기
  20가지 중 17), 몸 전체만큼 떼어 놓으면 미는 사람이 튕겨 나갔다. 일어나는 동안에는 지금처럼 서 있는 사람을
  비켜내며 15 cm 간격을 둔다. 미는 세기는 Alpha tuning 값이다.

### 2026-10-21 r46 바로 누움 기상·기상 공간·기상 보호 결정

- 바로 누움 GetUp은 두 손을 엉덩이 옆 바닥에 짚고(팔꿈치는 뒤) 상체를 일으킨 뒤, 손으로 바닥을 밀고 팔을 몸 옆으로
  내리며 발 위로 체중을 실어 일어선다. 엎드림 GetUp은 바꾸지 않는다. 일어선 직후 상대 쪽으로 몸을 돌리지 않고, 플레이어가
  이동·손 입력을 할 때부터 다시 상대를 바라본다.
- 일어날 공간(서는 자리·두 손 짚을 자리·몸통과 팔이 올라가는 길)에 무언가 있으면 짧게 기다리며 공간을 만든다. 서 있는
  캐릭터는 살짝 밀어내고(점수·Down·경직 없음), 움직이는 물체는 밀어내며, 고정 물체 옆에서는 누운 몸이 스스로 비켜난다.
  손은 빈 바닥에만 짚는다. 끝내 공간이 없으면 손을 짚지 않고 팔을 몸에 붙인 채 일어난다. 밀어내는 거리·대기 시간은 맵이
  나온 뒤 다시 정하는 Alpha tuning 값이다(현재 시제품 약 0.3 m·최대 1.2초). 대기 시간이 끝나도 서는 자리를 막는 것이
  캐릭터뿐이면 계속 밀어내며 그대로 일어난다(붙어 서서 계속 못 일어나게 막을 수 없다). 고정 물체가 막고 있을 때만 다시 눕는다.
  서 있는 캐릭터는 툭 치지 않고 공간을 침범한 깊이만큼 매 순간 살짝 비켜나게 한다(초당 0.3~0.8 m, 총 이동 약 0.3 m).
  공간 대기 중에 누운 몸은 누운 자세 그대로 두고(다리를 펴지 않는다), 기절 시간이 끝나는 즉시 비켜내기를 시작한다.
- 기절해 누워 있는 동안 서 있는 캐릭터가 걷거나 뛰어 몸에 닿은 채 밀고 들어오면 누운 몸이 아주 조금씩 밀린다(걸어서 1.5초
  밀면 약 0.1~0.15 m). 서 있는 캐릭터와 쓰러진 몸은 서로 관통하지 않는다(피부 기준 2 cm 이상 겹치지 않음). 잡으려고 뻗는 손과
  잡고 있는 손은 예외로 몸에 닿을 수 있다.
- 기상 동작(굴러 정렬·공간 대기·일어서기)이 시작되면 끝날 때까지 펀치·Dropkick은 맞지만 아무것도 쌓이지 않는다(점수·Down
  누적·콤보·다시 쓰러짐 없음). 맞으면 평소의 절반 정도만 밀리고, 맞은 표시는 작은 이펙트와 작은 소리뿐이다(히트스톱·번쩍임·
  화면 흔들림 없음). 잡기는 통하지 않고, 누가 끼어들어도 기상이 취소되지 않는다. 누워 대기하는 동안은 지금처럼 맞고 잡힌다.
  2026-10-20 결정의 GetUp 직후 보호 시간은 유지하되 기본값을 0.3초로 줄인다. 같은 날 처음엔 완전 무적(맞지 않음)으로
  정했다가, 맞는 반응은 보이고 카운트만 하지 않는 쪽으로 바꿨다. 낭떠러지가 있는 맵에서 기상 중 밀림으로 떨어뜨릴 수
  있는지는 맵이 나온 뒤 다시 본다.

### 2026-10-20 r46 달리기·날아차기·기절 회복 결정

- Walk와 Sprint는 다르게 읽혀야 한다. Walk는 몸통을 세우고 편 팔을 작게 앞뒤로 흔든다. Sprint는 상체를 앞으로
  기울이고 굽힌 팔을 몸 뒤까지 크게 흔들며 무릎을 높이 든다. 상대 가까이에서 걸을 때는 팔 흔들기를 줄여 펀치 시작 자세를 유지한다.
- Sprint 중(Sprint 입력+이동 속도 기준 이상+지면 지지)에는 손 입력이 Punch·Grab을 만들지 않는다. 좌/우 손 버튼의 새 누름은
  Dropkick 하나를 만들고, 누른 손 쪽을 바라보도록 몸을 옆으로 돌려 발부터 날아간다. 기존 Airborne Kick/Dropkick 입력 규칙은
  별도 결정 전까지 유지한다. (2026-10-30 대체: 땅에서 달릴 때는 펀치·잡기이고, 달리다 점프한 공중에서만 Dropkick이다.)
- 다리가 실제로 닿은 Dropkick 명중은 서 있는 대상을 즉시 Down시키고 피격 누적을 소비한다. 이 Down은 일반 DownEpisode로
  DownCount·groggy를 늘린다. 차는 쪽의 착지는 DropkickRecovery이며 Count·대기는 0이다.
- GetUp은 발을 놓인 자리에 고정한 채 그 위로 일어선다. 엎드림은 팔로 밀고 일어서며, 바로 누움은 상체를 먼저 일으킨다.
  옆으로 누웠거나 애매한 자세로 잠시 멈추면 가까운 앞/뒤 자세로 굴러 정렬한 뒤 일어난다.
- 2026-09-08 "잡힌 채 회복" 결정을 대체한다. 잡혀 있는 동안(들림·바닥 모두) Down 대기가 끝나면 GetUp 대신 짧게 버둥거린 뒤
  잡은 손을 끊고 빠져나온다. 이 해제는 Throw가 아니며 groggy timer를 늘리지 않는다. 버둥거리는 동안 잡은 쪽은 던질 수 있고,
  빠져나온 대상은 일어설 때까지 다시 잡을 수 없다.
- Down 뒤 GetUp을 마친 직후 짧은 보호 시간 동안은 어떤 공격으로도 새 Down이 시작되지 않고 물리 반응만 받는다. 보호 중
  직접 Punch·Grab·Dropkick을 시작하면 보호는 즉시 끝난다. 버둥거림·보호 시간은 Alpha tuning 값이다(현재 시제품 1초·0.3초, 2026-10-21에 0.6초에서 변경).

### 2026-09-05 공통 Grip·전 주기 변형·다방향 회복 결정

- 총기 Grip은 무기 종류와 좌우에 공통인 팔 뻗기 template 하나다. 동일 template를 실제 잡은 팔에
  적용하며 왼손·오른손 어느 쪽도 가능하다. 손 점유와 Main/Support 역할은 gameplay 정보이며
  Pistol/LongGun별 pose나 좌우별 별도 authored clip을 만드는 근거가 아니다. fire/recoil·reload clip0 유지.
- 리깅 QA는 걷기·뛰기 한 주기의 전 sample frame과 loop 경계에서 어깨·팔꿈치·골반·무릎의 꺾임,
  자기교차·면 뒤집힘·국소 압축/늘어남과 육안 자연스러움을 함께 확인한다. 한 정지 자세의 PASS로 대체하지 않는다.
- 회복 진입은 공격 방향이 아니라 Host가 확인한 실제 torso 자세와 지지면 normal을 사용한다.
  앞·뒤·좌·우 및 대각선·임의 yaw·경사면을 지원하고, 안정 지지나 clearance가 없으면 기다린다.
- 사용자가 권장안을 선택했다. 옆으로 누우면 현재 몸의 수평 방향을 보존하면서 가까운 앞/뒤 자세로
  정렬한 뒤 공통 face-up/face-down GetUp을 사용한다. 좌우 전용 GetUp clip은 추가하지 않는다.
  정렬과 GetUp은 순간이동·즉시 방향 반전 없이 연결하고 Host만 단계·완료를 판정한다.
- DropkickRecovery와 DownEpisode는 위 시각 경로를 공유하되 gameplay state·DownCount·groggy·Down Trigger는 분리한다.
  Upright Dropkick settle은 일어나기 없이 locomotion 복귀가 가능하며 떠 있거나 head-down이면 먼저 물리 안정화를 기다린다.


### 2026-09-05 점프 표현 변경

사용자 결정으로 전용 Jump/착지 authored clip 제작을 중단한다. 기존 Blender Action5는 비교 자료로 보존한다.
점프·낙하·착지 판정은 Unity Rigidbody·중력·실제 접촉이 담당하고, 공중 다리 접기와 충격에 따른 착지 압축은
읽기 전용 물리 상태를 따르는 간단한 procedural 하체 pose로 표현한다. 승인 펀치·공통 총기 Grip과 팔 행동은 유지한다.
준비 clip 종료 대기나 Animation Event에 의한 점프 impulse 지연은0이다.
후속 사용자 요청으로 앞뒤·좌우·대각선 점프와 공중 방향 변경에서도 착지→Idle/Walk/Sprint가
자연스럽게 이어져야 한다. 보행 phase 재시작·순간 방향 반전·착지 clip 대기로 인한 이동 차단은 하지 않는다.

### 2026-09-05 외형·내부 리그 적용 범위

사용자가 기존 Neck 제한은 외형에 관한 것임을 명확히 했다. 보이는 목과 별도 목 외형은 0이며,
머리를 지지하는 내부 `Chest → Neck → Head` Bone은 허용한다. r20의 내부 Neck은 이 외형 계약의 위반이 아니다.
9월 4일 Idle/Walk/Sprint·Firearm clip0·Dropkick/shared GetUp 결정은 유지한다.
이번 문서 동기화·후속 작업 지시는 리그/포즈 결과의 시각 승인이나 UG-C1B·Player Build 승인을 대신하지 않는다.

### 0.0 2026-09-04 Action Presentation 결정

- `Idle`은 양팔을 몸통에 붙여 쉬는 pose, `Walk`는 작은 앞뒤 팔 swing과 보행 leg motion, `Sprint`는
  큰 앞뒤 팔 swing과 더 빠른 leg cadence를 사용한다. 세 동작은 모두 in-place다.
- Firearm Grip은 Pistol의 기존 Main hand와 LongGun의 기존 Main+Support hand 수를 유지하되, 해당 팔을
  앞으로 뻗는 단순 공통 pose로 표현한다.
- Pistol·LongGun의 별도 authored fire/recoil animation clip은 만들지 않는다. Host의 bounded Unity
  Rigidbody/Joint recoil이 Grip pose의 팔과 Weapon을 위로 움직이고 승인 spring/damping으로 복귀시킨다.
- `DropkickRecovery`는 `DownEpisode`와 분리된 non-Down gameplay state를 유지한다. 물리 tumble 뒤 실제로
  누운 경우에만 Ragdoll 경로의 face-up/face-down GetUp 시각 모션을 공유하며 DownCount·groggy·Down Trigger는 0이다.

### 0.1 1.8.0 개정 요약

- Match의 persistent HUD를 제거하고 transient `3·2·1`, Round 사이 평문 Patch 선택·결과,
  `OpponentLeft`·`HostLoss`·오류와 on-demand Tab만 Player UI로 허용했다.
- Match `Esc`를 simulation을 멈추지 않는 local-only menu로 고정하고 local input neutral·Mouse all-up
  재무장 경계를 추가했다.
- 명시적 Guest Leave, 예상치 못한 30초 Disconnect, timeout Forfeit, 남은 참가자 수와 Lobby 복귀 규칙을 고정했다.
- Alpha 품질 범위를 Greybox Lobby, 최소 placeholder Cosmetic, 한국어 단일 언어, BGM 0과 기본
  combat·weapon·environment SFX로 제한했다.

### 0.2 1.7.0 개정 요약

- Pistol은 press당 semi-auto 한 발·total7, LongGun은 hold full-auto·total30이며 reserve/reload는 0으로 확정했다.
- Ammo 0은 Host forced release→`SpentPendingCleanup 2~4초`→deadline remove이며 cap을 차지하고 replacement는 다음 Pulse만 사용한다.
- Host visible Projectile의 fixed-step swept SphereCast, first-hit·no-pierce/ricochet·gravity0 START·TTL/OOB/Result/reset을 확정했다.
- Pistol narrow spread·strong single recoil, LongGun deterministic `RecoilAccumulator/SpreadBloom`과 Host Unity physics+read-only recoil pose를 확정했다.

### 0.3 1.6.0 개정 요약

- Ground L/R tap은 해당 손 Punch, hold는 기존 Grab으로 유지하고 Airborne tap은 좌우 발 Kick으로 분기했다.
- Airborne 양 button chord의 Dropkick, episode당 `AirAttackToken` 1개, bounded recovery와 no-Down 경계를 확정했다.
- Kick·Dropkick을 Host-confirmed Attack/Patch source로 연결하고 Animation·root motion을 read-only 표현으로 분리했다.
- W1은 승인 Air attack mapping을 덮어쓰지 않으며 airborne WeaponUse 여부·별도 입력만 후속 결정하게 했다.
- 무기 기능 ID는 유지하면서 M1911-inspired Pistol, AK-47-inspired LongGun, baseball Bat와 construction
  sledgehammer의 brand-free low-poly reference role을 고정했다.

### 0.4 1.5.0 개정 요약

- 라운드당 무기 한 개만 공급하는 안을 폐기하고, 인원별 첫 Pulse·반복 간격·동시 존재 cap을 가진
  Host 권한 반복 무기 보급을 Alpha 기준으로 확정했다.
- 초기 승인 Catalog를 `PATCH-PROT-001..012`로 확장하고 무기 보급 2개와 Host-confirmed Weapon Hit
  강제 Drop 2개를 추가했다.
- supply cap은 `Incoming + Loose + Held`를 모두 세며, cap 부족·OOB·SuddenDeath·Round reset의
  backlog 없는 처리와 결정적 Weapon bag·Safe DropZone 경계를 고정했다.
- Alpha 패치 UI는 계속 평문 기능 화면만 사용하고 Guest `ReadyTeal + check + 상태 문구` 계약을 유지한다.

### 0.5 1.4.0 개정 요약

- 사용자 노출 명칭을 `패치`로 고정하고 당시 Character 후보 `PATCH-PROT-001..008`의 상세 source를
  `PATCH_DESIGN.md`로 분리했다. 현행 초기 Catalog 범위는 1.5.0의 Patch12가 대체한다.
- Alpha Patch 화면은 평문 2×2 선택·남은 시간·확정 결과·활성 목록과 실제 적용 검증으로 제한했다.
- 최종 icon·animation·VFX·SFX·layout은 후속으로 미루고 runtime의 semantic event/read-model 경계만 Alpha core에 둔다.

### 0.6 1.3.0 개정 요약

- Alpha 연결을 별도 계정·Party Backend 없이 LAN/direct endpoint 기반 2·3·4인 Host-authoritative 세션으로 단순화했다.
- Steam 인증·친구 초대·초대 코드·P2P/SDR는 Alpha 이후 G4 제품 통합으로 이동했다.
- Coordinator, 별도 Backend, DB, blob store, bake worker와 Dedicated Server를 제품 구성에서 제거했다.
- Host Ready와 Lobby 물리 StartLever를 제거하고, Host의 고정 action slot에 처음부터 Start Button을 배치했다.
- Guest Ready와 Host Start 조건, Lobby Cursor 복귀, Sprint, 반복 Down/Ragdoll groggy 누적을 확정했다.
- 외형 Preset을 local atomic save로, 외형 공유를 Host 검증 뒤 P2P relay로 변경했다.
- 실제 총기·근접 무기 전투와 W1 입력 결정을 Alpha 범위에 포함했다.
- 공개 매치메이킹, 랭크, MMR을 현재·향후 범위에서 제거했다.

---

## 1. 제품 정의

### 1.1 한 줄 설명

2~4명의 친구가 좌우 손을 각각 조작해 서로를 붙잡고 던지며, 맵 밖이나 맵 고유 치명
기믹으로 탈락시키는 3D 온라인 물리 난투 게임이다. 라운드의 패자는 다음 라운드부터
모두에게 적용되는 전역 패치를 만들어 익숙한 싸움의 규칙을 바꾼다.

### 1.2 제품 비전

친구가 만든 한 문장 때문에 익숙했던 싸움이 즉시 망가지고, 그 원인과 결과를 모두가
이해하며 웃을 수 있는 짧고 반복 가능한 물리 파티게임을 만든다.

### 1.3 핵심 재미

1. **기본 난투**: 이동, 점프, Sprint, 양손 Punch·Grab, 공중 Kick·Dropkick, 잡은 대상 던지기와 무기 사용만으로 재미가 난다.
2. **환경 활용**: 링아웃과 맵 내부의 고유 `LethalHazard`를 모두 공격 수단으로 사용한다.
3. **규칙 변화**: 2인에서는 패자, 3·4인에서는 최초 탈락자가 `Trigger → Effect` 패치를 만들고 최대 세 개가 누적된다.
4. **대기 없는 놀이**: 접속 직후 Lobby에서도 같은 캐릭터와 조작으로 친구와 논다.
5. **자기 표현**: 직접 그린 외형과 자유 배치한 3D 치장으로 한 캐릭터를 각자 다르게 만든다.

### 1.4 설계 원칙

- 패치가 없어도 기본 전투가 재미있어야 한다.
- 혼란은 허용하되 타격, 탈락과 패치 발동 원인은 읽혀야 한다.
- 모든 gameplay 판정은 방장 PC의 `AuthorityHost`가 내린다.
- 2인, 3인, 4인이 같은 맵·규칙·카메라 계약을 사용한다.
- UI는 전투 화면을 가리지 않고 현재 가능한 행동과 막힌 이유를 보여준다.
- 외형은 자유롭지만 Collider, 질량, reach, Camera bounds와 능력치를 바꾸지 않는다.
- 제품 기능을 위해 별도 운영 Backend나 Dedicated Game Server를 요구하지 않는다.

---

## 2. 사용자와 세션

### 2.1 대상 사용자

- 음성 채팅 등 외부 도구로 대화하며 비공개로 모이는 2~4인 친구 그룹
- 잡기, 던지기, 환경 킬과 물리 실수에서 재미를 느끼는 파티게임 플레이어
- 직접 그린 외형과 치장을 친구에게 보여주고 싶은 플레이어
- 1.0 이후 승인된 구성요소로 안전한 Workshop 맵을 만들 제작자

### 2.2 권한 모델

- 방을 연 플레이어의 Unity 프로세스가 자기 캐릭터 실행과 모든 참가자의 최종 판정을 함께 맡는
  `AuthorityHost`다. 별도 Server 프로세스는 없다.
- Guest는 입력을 보내고 예측·보간·표현을 담당한다.
- Host는 이동, 손 상태, AirAttackToken·Kick·Dropkick, Grab, 충돌, Down/Ragdoll, 무기, 탈락, 점수,
  패치와 Scene 전환을 판정한다.
- P2P는 전송 방식이며 Peer 간 분산 권한을 뜻하지 않는다.
- Guest가 명시적으로 Leave하면 reconnect grace 없이 즉시 Forfeit한다. Lobby에서는 slot을 즉시 제거하고,
  Match에서는 아래 참가자 수 규칙을 적용한다.
- 예상치 못한 Guest disconnect에는 30초 grace를 적용한다. 이 동안 Input은 Neutral이지만 Character는
  물리 World에 남아 충돌·피해·Down·탈락 대상이고 Alive라면 Camera subject로 유지한다.
- Guest가 grace 안에 돌아오면 Host의 현재 Alive 또는 Spectator 상태로 복원한다. Timeout은 Forfeit이며
  Forfeit 자체는 PatchAuthor가 될 수 없다.
- Forfeit 뒤 permanent participant가 2명 이상이면 3·4인 Match를 계속한다. 1명만 남으면 해당 시점의
  score와 Patch를 추가하지 않고 `OpponentLeft`를 잠깐 표시한 뒤 같은 Lobby로 돌아간다.
- Host가 명시적으로 Leave하거나 연결을 잃으면 Host Migration 없이 Session을 종료한다.

### 2.3 제품이 사용하지 않는 서버 구성

다음 구성은 Alpha뿐 아니라 현행 제품 구조에 존재하지 않는다.

- 별도 Backend 또는 Game Coordinator
- 계정·Party·경기용 자체 Database
- 외형용 blob store 또는 bake worker
- 운영형 Dedicated Game Server와 server allocation
- gameplay relay를 수행하는 자체 서비스
- Docker, OCI, Compose와 container image

Steam 단계에서는 Steam의 Lobby·identity·P2P/SDR·Workshop 서비스를 사용하지만 자체 Backend를
추가하지 않는다.

---

## 3. 전체 플레이 흐름

```text
MainMenu
→ Host Session 생성 또는 참가
→ InteractiveLobby FreeRoam
→ C로 CharacterCustomizer 또는 Local Preset 적용
→ Host Appearance Validation / P2P Appearance Sync
→ Guest Ready · Host Start Gate
→ Host Start Button
→ LobbyLaunchSequence
→ Internal RandomMap Selection
→ MatchLoading
→ RoundIntro
→ RoundCountdown 3초
→ Playing
→ SuddenDeath (필요 시)
→ RoundResult
→ PatchSelection / PatchResult (최종 Round가 아닐 때, Alpha는 plain text)
→ 다음 RoundIntro
→ MatchResult
→ 같은 Session의 InteractiveLobby Return
→ Guest NotReady · Host Start Gate 재개
```

Lobby, MatchLoading, 모든 Round, MatchResult와 Lobby 복귀는 같은 AuthorityHost process와 active
connection을 유지한다. 경기마다 새 서버를 배정하거나 Host를 교체하지 않는다.

Match 중 명시적 Guest Leave 또는 disconnect timeout은 Forfeit다. 남은 permanent participant가 2명 이상이면
현재 Match를 계속하고, 1명뿐이면 Round score·Patch를 만들지 않고 `OpponentLeft` 뒤 Lobby로 복귀한다.
Host Leave·Loss는 어느 phase에서든 Session을 종료한다.

---

## 4. 조작과 캐릭터 상태

### 4.1 키보드·마우스 기본 조작

(2026-10-28 대체: 마우스로 시선을 돌리고 몸은 시선 방향을 보며, `WASD`는 시선 기준 이동, 펀치는 누르는 순간 나간다. 상단 2026-10-28 결정 참조.)

| 입력 | 행동 |
|---|---|
| `WASD` | 공용 카메라 화면 축 기준 이동과 이동 방향 자동 회전 |
| `Left Shift` hold | Lobby·Match 공통 Sprint |
| `Space` | Jump |
| `LMB` | Ground quick tap은 왼손 Punch, Airborne quick tap은 왼발 Kick, hold는 왼손 Grab, 잡은 뒤 release는 Throw |
| `RMB` | Ground quick tap은 오른손 Punch, Airborne quick tap은 오른발 Kick, hold는 오른손 Grab, 잡은 뒤 release는 Throw |
| `C` | Lobby 어디서든 CharacterCustomizer 진입 요청 |
| `E` | Guest만 자신의 Ready/CancelReady 전환 |
| `Tab` | Match의 점수·활성 패치 Overlay |
| `Esc` | Lobby Cursor Mode 또는 Match local-only menu |

`Q/E` 회전과 플레이어별 Camera 회전·Zoom은 제공하지 않는다. 이동 입력이 있으면 캐릭터가
그 방향으로 자연스럽게 회전하고, 입력이 없으면 마지막 방향을 유지한다.

Match `Esc` menu는 Pause가 아니다. 열려 있는 동안 AuthorityHost simulation, Round timer, Hazard와
다른 Player는 계속 진행하고 해당 local Player의 gameplay Input만 Neutral이다. Menu를 닫은 뒤
LMB/RMB가 모두 Release된 것을 확인할 때까지 Hand·Weapon Input을 재무장하지 않으며 held/up sample을
새 Punch·Kick·Grab·WeaponUse로 해석하지 않는다.

### 4.2 Sprint

- `Left Shift`를 누르는 동안만 Sprint가 적용된다.
- Lobby와 Match가 같은 Sprint 규칙을 사용한다.
- Stamina, 소모 게이지, 회복 대기와 Sprint 전용 HUD를 만들지 않는다.
- 이동 배율과 가속 보정은 `MovementTuningProfile`의 Alpha tuning 값이다.
- Sprint는 Grab·충돌·무기 판정의 AuthorityHost 소유권을 바꾸지 않는다.

### 4.3 Ground Punch와 Grab 의도 판별

손 버튼 down은 즉시 Punch를 발생시키지 않고 해당 손을 `HandIntentPending`으로 만든다.

- threshold 전에 놓으면 한 번의 Strike로 확정한다.
- threshold까지 유지하면 Strike 없이 GrabSeek로 전환한다.
- 유효 대상에 닿으면 Grabbing이다. 잡은 동적 대상을 버튼을 놓아 던진다(사용자 결정 2026-09-06). 별도 들기 키나 들기 완료 조건은 없다.
- 같은 대상을 양손으로 잡으면 한 손 release는 그 손만 해제하고, 마지막 손 release에서 bounded Throw impulse를 한 번 적용한다. 서로 다른 대상은 각 손 release로 독립 처리한다.
- 2026-09-17 사용자 결정: 쓰러진 상대도 잡아서 들어 올릴 수 있어야 한다. Down 자체로 무중력화하지 않고, 지지된 캐릭터가 실제로 잡고 들어 올리거나 들고 있는 동안에만 대상 중력의 일부를 위쪽 힘으로 보조한다. 질량·관성과 힘없는 관절 상태는 유지하며 보조는 대상당 한 번만 적용한다.
- 마지막 손 release·강제 취소·유효 접촉/대상 상실·보유자 공중 전환에서 들기 보조를 즉시 중단한다. 상호 잡기는 자동 들기를 막고, 상대를 잡고 뛰는 높이는 혼자보다 낮게 유지한다. 보조 비율은 검토 후보의 tuning 값이다.
- 대상 미획득·메뉴·Reset·Grip break·대상/손 제어권 상실은 Throw를 만들지 않는다. 벽/ledge 고정 잡기와 WeaponUse의 별도 계약은 이 동적 대상 규칙으로 덮어쓰지 않는다.
- 대상에 닿기 전 GrabSeek를 놓아도 Punch로 되돌리지 않는다.
- 시작 후보는 150ms이며 120·150·180ms를 Alpha에서 비교해 tuning profile에 고정한다.

따라서 잡기를 시도하기 전에 Punch가 한 번 나가지 않는다.

### 4.4 Air Kick·Dropkick과 Grab 우선순위

Airborne이면서 Down/Ragdoll Episode가 아닌 동안 같은 LMB/RMB는 발 공격 context를 사용한다.
`Airborne Episode`는 stable Grounded를 떠난 뒤 다시 stable Grounded가 될 때까지의 권한 구간이며
Down/Ragdoll Episode와 구분한다.

- threshold 전에 빠르게 놓은 LMB/RMB는 chord 대기 뒤 각각 왼발/오른발 Kick 후보가 된다. 반대
  button down edge 없이 `DualClickChordWindow`가 닫혀야 단일 Kick 한 번으로 확정한다.
- 반대 두 button의 down edge가 `DualClickChordWindow` 안에 들어오면 두 pending을 즉시 소비해
  Dropkick 한 번으로 확정한다. 두 button의 quick release를 추가로 요구하지 않는다.
- Chord 비교값은 60·80·100ms, Alpha `START`는 80ms다.
- chord가 성립하기 전에 하나라도 기존 `GrabHoldThreshold`를 넘겨 hold하면 해당 pending Kick을 취소하고
  그 손의 Hand/ledge GrabSeek로 전환한다. 확정된 Dropkick은 이미 두 pending을 소비한다.
- 같은 chord가 좌우 단일 Kick 두 번이나 Kick+Dropkick을 함께 만들면 실패다.

각 Airborne Episode는 `AirAttackToken` 한 개만 가진다. 좌우 Kick 또는 Dropkick 하나가 Token을 소비하며,
Token을 쓴 뒤의 quick tap/chord는 추가 공중 공격을 만들지 않지만 hold Grab은 계속 사용할 수 있다.
안정적인 Grounded, GetUp 완료 또는 Round reset에서만 Token을 1로 복원한다.

Dropkick은 승인 profile의 bounded forward impulse, 감소된 air steering과 일반 Kick보다 강한 bounded
knockback을 사용한다. 착지·공격 종료·빗나감 뒤에는 짧은 `DropkickRecovery`와 physics tumble을 거친다.
이 tumble은 Down/Ragdoll Episode가 아니며 `DownCount`를 늘리거나 `TRG-DOWN-EPISODE-START`를 만들지 않는다.
Token이 먼저 복원돼도 DropkickRecovery가 끝나기 전 새 Punch·Kick·Dropkick·Weapon Attack은 0이다.

Kick·Dropkick의 action, hit와 physics 결과는 AuthorityHost만 확정한다. 유효 hit는
`TRG-ATTACK-HIT-CONFIRMED`의 `Kick` 또는 `Dropkick` SourceKind가 된다. 좌우는 Action/Anchor context로
보존하며 별도 SourceKind로 나누지 않는다. 이 hit에는
`PATCH-PROT-003..004`를 적용할 수 있다. Weapon source가 아니므로 `TRG-WEAPON-HIT-CONFIRMED`와
`PATCH-PROT-011..012`는 발생하지 않는다.

W1은 이 Airborne L/R tap·dual chord·hold Grab mapping을 덮어쓸 수 없다. W1 전에는 Airborne에서
Kick/Dropkick이 우선하며 WeaponUse를 같은 tap/chord로 해석하지 않는다. Airborne WeaponUse 허용 여부와
별도 action·mode 입력은 W1 사용자 Gate에서 결정한다.

### 4.5 Down/Ragdoll과 groggy 누적

- AuthorityHost가 Match Round 안에서 Down 또는 Ragdoll 진입을 확정할 때마다 해당 플레이어의 groggy stack을 한 번만 증가시킨다.
- 첫 Down은 기본 시간을 사용하고, 같은 Round의 두 번째 Down부터 진입할 때마다 groggy·down duration이 증가한다.
- 기본 시간, 진입당 증가량과 최대 시간은 `PhysicsTuningProfile`의 Alpha tuning 값이다.
- 한 번의 상태 진입을 여러 frame이나 여러 충돌 callback으로 중복 계산하지 않는다.
- 다음 Round baseline reset에서 모든 플레이어의 stack을 0으로 만든다.
- Lobby Ragdoll은 항상 BaseDuration을 사용하고 Match용 groggy stack을 증가시키지 않는다.

2026-09-09 확정 정책: [빠른 펀치·부위별 누적 후보](../artifacts/reports/R20_FAST_PUNCH_PRECISION_20260909.md)는 몸통·팔다리1점, 머리2점으로 누적한다. 넉다운 기준은10→9→8→7→6점에서 멈추며 기존 groggy 대기 시간 증가도 유지한다. 누적은 시간이 지나도 감소하지 않고 새 Down에서 소비하며, Round reset은 누적과 DownCount를 초기화한다. Down 중 추가 타격은 물리 반응만 적용하고 점수·Count·timer를 늘리지 않는다. 머리 보너스는 실제 머리 접촉에만 적용한다. 기존 항상5회 고정은 이전 비교 정책이다.

2026-09-08 이전 피격 정책: 유효 공격의 넉다운용 피격 누적은 시간이 지나도 감소하지 않는다. 넉다운까지 필요한 총 타격 수는 DownCount와 관계없이 고정한다. 새 Down에서 현재 피격 누적만 소비하고, 반복 Down에서는 groggy 대기 시간만 상한까지 증가시킨다. Down 중 추가 타격은 물리 반응만 적용하며 새 누적·DownCount 증가·timer 연장은 없다. 다음 Round에서 누적과 DownCount를 초기화한다. 넉다운 대기 중에는 authored pose/animation이나 자세 복원력 없이 중력·충돌·관절 연결에 맡겨 힘 풀린 인형처럼 눕는다. 대기 종료 뒤 유효 지지/공간이 확보되면 기존 방향별 GetUp으로 회복한다.

(2026-10-20 대체: 잡힌 채 대기가 끝나면 버둥거린 뒤 빠져나온다. 상단 2026-10-20 결정 참조.) 후속 사용자 결정: 잡힌 캐릭터도 넉다운 대기 시간이 끝나고 지지/기립 공간이 확보되면 잡기를 유지한 채 회복할 수 있다. 회복을 이유로 자동 release/Throw하거나 groggy timer를 늘리지 않는다. 실제 힘·거리·피로·대상 상실에 따른 기존 Grab break는 유지한다.

앞·뒤·좌·우 어떤 방향의 Down도 실제 torso·지지면 판별 뒤 회복한다. 옆으로 누운 경우에는
현재 수평 방향을 보존해 앞/뒤로 정렬하고 공통 GetUp을 사용한다. 안정 지지·공간이 없으면 기다린다.

### 4.6 공용 카메라

(2026-10-28 대체: 플레이어별 3인칭 카메라. 상단 2026-10-28 결정 참조.)

- Lobby와 Match는 한 개의 `SharedGameplayCamera`를 사용한다.
- Host가 active character Root와 bounds로 Focus와 Dolly 목표를 계산하고 Client가 부드럽게 보간한다.
- 플레이어와 관전자는 같은 구도를 본다.
- Ragdoll 팔다리 흔들림과 Guest의 예측 위치는 Camera 목표를 만들지 않는다.
- 탈락자와 Lobby 밖 추락자는 추적 대상에서 제외하고 재구도는 Damping한다.
- Camera profile의 정확한 수치는 2·3·4인 Alpha capture와 플레이테스트로 tuning한다.

### 4.7 Hybrid Animation·Presentation Matrix

Alpha는 다음 최소 상태를 같은 Authority action/state에서 읽어 표현한다.

- in-place Idle(팔을 몸통에 붙임)·Walk(작은 팔 swing+보행 leg)·Sprint(큰 팔 swing+빠른 leg cadence)와 Jump takeoff·airborne·landing phase
- 왼손·오른손 Punch
- 왼발·오른발 Air Kick
- Dropkick·별도 non-Down `DropkickRecovery`·physics tumble과 방향별 shared GetUp presentation
- Grab·release Throw(별도 Lift 조작0)
- Firearm forward-arm Grip·physics recoil과 Melee Swing
- Ragdoll·GetUp

Animation, visual pose와 blend는 gameplay action·hit·impulse·Collider·Down을 확정하지 않는다. Gameplay
root motion은 0이며 Host state와 physics 결과를 read-only로 따라간다. 2·3·4인 공용 Camera에서 좌우 공격,
Dropkick 방향, Grab과 Weapon attack 원인을 구분할 수 있어야 한다.

---

## 5. 전투, 무기와 탈락

### 5.1 기본 행동

- 이동·Sprint·Jump
- 좌우 손 Punch, Grab과 Release
- Airborne 좌우 Kick과 dual-click Dropkick
- 상대·소품 잡기와 release 시 이동 관성을 유지하는 던지기; 무기 입력은 W1 계약에 따른다
- 충격에 따른 Stun, Down과 Ragdoll
- 사용자 결정: 던져진 캐릭터의 후속 일반 물리 충돌은 추가 Damage와 피해 누적에서 제외한다. 벽·바닥·일반 물체/캐릭터에 연속으로 부딪혀도 충돌 피해를 더하지 않는다. 물리 반응은 유지하며 기존 명시적 Hazard·OOB 탈락 규칙을 피해 면역으로 바꾸지 않는다.
- 움직이는 소품과 맵 장치의 물리 조작

### 5.2 탈락 경로

- `OutOfBounds`: 권한 core body가 최종 OOB Volume에 들어가면 탈락한다.
- `LethalHazard`: 맵 안에서도 승인된 치명 구간과 조건이 성립하면 즉시 탈락한다.
- `DisplacementHazard`: 밀거나 날려 OOB를 유도하지만 자체로 직접 탈락시키지 않는다.
- 높은 맵은 벽·가장자리를 붙잡아 복구할 수 있는 RecoveryBand와 그 아래 최종 OOB를 분리한다.
- 치명 기믹은 작동 전에 시각·음향 예고와 회피·구출 구간을 제공한다.

### 5.3 실제 무기 전투

실제 총기와 근접 무기 전투는 Alpha 범위다. Character Grip Benchmark만 만들고 끝내지 않는다.

- Alpha 대표 기능 ID는 `Pistol`, `LongGun`, `Bat`, `Hammer`다. 실제 모델명은 사용자-facing 이름으로
  노출하지 않는다.
- `Pistol`은 M1911을 reference role로 삼은 brand-free low-poly 권총, `LongGun`은 AK-47을 reference
  role로 삼은 brand-free low-poly 장총이다. 정확 복제, 제조사 trade dress, logo·각인·serial은 사용하지 않는다.
- `Bat`은 logo 없는 low-poly baseball bat, `Hammer`는 logo 없는 low-poly construction sledgehammer다.
- 좌우 손 Main Grip과 필요한 Support Grip, Pickup, Held, Use, Drop, loose physics와 Reacquire를 검증한다.
  Pistol Main hand와 LongGun Main+Support hand 수는 유지하되 Firearm Grip의 해당 팔은 앞으로 뻗는 단순
  공통 pose를 사용한다.
- 발사·Swing·Impact·탄약·피해·Stun·Ragdoll·ringout attribution은 AuthorityHost가 판정한다.
- 무기는 Character collider, 기본 hand reach, mass baseline과 Camera subject bounds를 바꾸지 않는다.
- Round reset은 떨어진 무기, ownership과 일시 weapon state를 맵 baseline으로 복원한다.

Firearm의 승인 구조는 다음과 같다.

| 기능 ID | Fire mode | Spawn 총 Ammo | Reserve·Reload |
|---|---|---:|---|
| `Pistol` | Host가 수락한 WeaponUse press edge당 semi-auto 1발 | 7 | 없음 |
| `LongGun` | 유효 WeaponUse hold와 cadence 동안 full-auto | 30 | 없음 |

- 각 Spawn은 full Ammo로 시작하며 reserve ammo, magazine 교체, reload command·state와 ammo pickup은 0이다.
- 각 Shot은 Host가 owner·held·phase·cadence·Ammo를 검증하고 Ammo-1과 Projectile Spawn을 원자 처리한다.
- 마지막 Shot 뒤 Ammo가 0이면 Host가 Weapon을 forced release해 `SpentPendingCleanup`으로 전환한다.
  Spent는 `START 2~4초` cap을 차지한 뒤 deadline에 제거되며 replacement는 다음 정규 Supply Pulse만 사용한다.
- Fire와 Projectile은 `Playing + SuddenDeath`에서 유효하고 `RoundResult`부터 새 Fire 0·active Projectile 0이다.

Projectile은 Host가 muzzle에서 생성하는 실제 visible object다. Host fixed-step은 이전 위치→다음 위치를
swept SphereCast해 첫 Map blocker 또는 Character hit 하나에서 종료한다. Alpha Projectile은 gravity 0
`START`, pierce·ricochet·다중 Character hit 0이며 TTL·Projectile OOB·RoundResult·reset에서 제거한다.
Projectile·recoil은 Lever·Crane·Hook·Panel·Hazard phase와 prop을 원격 작동하거나 impulse로 움직이지 않는다.

Recoil은 Host Unity physics가 직접 표현한다. Pistol은 좁은 base spread와 강한 single-shot recoil을
사용하고, LongGun은 연사 중 bounded `RecoilAccumulator`와 `SpreadBloom`을 deterministic `ShotSequence`로
누적해 지속 연사일수록 덜 정확해지고 release 또는 승인 gap에서 회복한다. 별도 authored fire/recoil
animation clip은 0이다. Host의 bounded Rigidbody/Joint impulse·torque가 앞으로 뻗은 Grip pose의 팔과
Weapon을 위로 움직이고 승인 spring/damping으로 복귀시킨다. 이 움직임과 camera cue는 Shot 방향·Hit·
Rigidbody authority를 다시 계산하지 않는다.

LMB/RMB의 Punch·Grab과 실제 WeaponUse·Drop을 구분하는 `W1` 입력 결정은 Alpha 안의 선행 Gate다.
`Context Hand`, `Weapon Mode`, `Separate Use` 비교 결과를 사용자에게 제시하고 하나를 승인받은 뒤
실제 무기 전투를 구현한다. W1은 Airborne L/R Kick·dual-click Dropkick·hold Hand/ledge Grab mapping을
덮어쓰지 않는다.
Airborne WeaponUse를 허용할지와 그 별도 action/mode 입력도 W1에서 승인하며, 그 전에는 Air attack이
우선이다. 승인 전에는 임의 입력을 확정하지 않는다.

### 5.4 반복 무기 보급

라운드당 무기 한 개만 배치·공급하는 안은 사용하지 않는다. 각 Round의 `Playing` 시작을 기준으로
AuthorityHost가 다음 `START` profile의 반복 Supply Pulse를 판정한다.

| 인원 | 첫 Pulse | 반복 간격 | 동시 존재 cap |
|---:|---:|---:|---:|
| 2인 | 10초 | 22초 | 2개 |
| 3인 | 8초 | 16초 | 2개 |
| 4인 | 6초 | 12초 | 3개 |

- Host는 Round 초기 participating roster로 supply profile을 한 번 선택해 그 Round의 SuddenDeath·Result까지
  고정한다. Disconnect·Reconnect·중도 Forfeit는 현재 Round profile을 바꾸지 않고 다음 Round에서만 반영한다.
- cap은 `Incoming + Loose + Held + SpentPendingCleanup` Weapon Instance를 모두 센다.
- Base Pulse는 빈 capacity가 있을 때 무기 한 개를 admission한다. cap이 가득 차면 0개와
  `CapacityLimited`를 기록하고 그 Pulse를 건너뛰며 backlog, catch-up과 즉시 재시도를 만들지 않는다.
- Weapon이 OOB로 제거돼 capacity가 생겨도 즉시 보충하지 않고 다음 정규 Pulse에서 다시 판정한다.
- Supply와 파생 Wave의 admission은 `Playing`에서만 가능하다. SuddenDeath 진입 또는 Round Result에서
  남은 정규 Pulse와 파생 Wave를 취소하되 이미 존재하는 Weapon, Spent deadline과 Firearm combat은
  RoundResult까지 유지한다.
- Host는 Round마다 `MatchSeed + Round + WeaponCatalogVersion`에 기반해 Pistol·LongGun·Bat·Hammer가
  한 번씩 들어 있는 결정적 shuffle bag을 만들고 검증된 Safe DropZone을 결정한다.
- 실제 admission된 Spawn만 bag cursor를 소비한다. cap 때문에 생성되지 않은 수량은 cursor를
  소비하지 않으며 bag이 끝나면 결정적인 다음 bag을 만든다.
- Host는 admission과 landing에 Character·Weapon·moving part가 없는 `LandingClearance`를 검사한다.
  admission 시 유효 Zone이 없으면 `NoSafeDropZone`으로 생성하지 않고, landing이 계속 막히면 bounded
  `START 1~2초` 뒤 `LandingBlocked`로 제거한다. 두 경우 모두 피해·backlog·즉시 재투하는 없다.
- `Incoming` Weapon은 Character Damage·Down·Knockback·Grab·Pickup, 다른 Weapon 충돌, Patch Trigger와
  Map control·Hazard interaction을 만들거나 Camera subject가 되지 않는다. 안전하게 착지한 뒤 `Loose`가
  되며, Round reset은 Incoming·Loose·Held·Spent, Ammo·Projectile·Recoil/Spread와 supply schedule을
  모두 baseline으로 복원한다.
- 각 Map은 회수 불가능한 Loose Weapon용 Host `WeaponCleanupBoundary`를 제공한다. Held Weapon은 owner가
  유효한 동안 Collider 일부만 경계를 넘었다고 제거하지 않으며 cleanup 뒤 보충은 다음 정규 Pulse에서만 한다.

---

## 6. Match, Round와 패치

### 6.1 승리 규칙

- Round의 마지막 생존자가 1점을 얻는다.
- 먼저 4점을 획득한 플레이어가 Match를 이긴다.
- 기본 Round 제한 시간은 60초다.
- 시간이 끝났을 때 생존자가 둘 이상이면 Sudden Death로 반드시 승자를 정한다.
- Match 승자가 결정된 뒤에는 새 패치를 만들지 않는다.

### 6.2 패치 작성자와 흐름

- 플레이어에게 보이는 공식 명칭은 `패치`다.
- 2인에서는 해당 Round 패자가 패치를 만든다.
- 3·4인에서는 가장 먼저 탈락한 플레이어가 패치를 만든다.
- 명시적 Leave 또는 disconnect timeout의 Forfeit는 PatchAuthor 선정 사건이 아니다. Grace 중 정상
  gameplay 탈락이 먼저 확정된 경우에는 그 탈락과 Forfeit를 구분한다.
- 작성자는 Trigger 후보 둘 중 하나를 고른 뒤 호환 Effect 후보 둘 중 하나를 고른다.
- 완성된 패치는 다음 Round부터 모든 플레이어에게 적용된다.
- 선택하지 못하면 AuthorityHost가 노출된 유효 후보 중 하나를 자동 선택한다.
- 자유 텍스트와 특정 플레이어만 대상으로 삼는 패치는 사용하지 않는다.
- 승인 Trigger·Effect, Patch12 조합, 대상 규칙과 충돌 tag의 상세 source는 `PATCH_DESIGN.md` 0.5.0이다.

Alpha Patch 화면은 기능 확인을 위한 다음 평문 정보만 요구한다.

- Trigger 후보 2개와 선택 뒤 Effect 후보 2개
- 남은 선택 시간
- 확정된 패치 한 문장
- 현재 활성 패치 최대 3개의 텍스트 목록

최종 icon, animation, 전용 VFX·SFX와 완성 layout은 Alpha 승인 조건이 아니다. Authority runtime은
선택·활성·발동·만료의 semantic event와 read-only state를 제공하고, Alpha text view와 후속 제품
presentation은 이를 소비할 뿐 gameplay state를 직접 바꾸지 않는다.

### 6.3 누적과 초기화

- 활성 패치는 최대 3개다.
- 네 번째 패치가 추가되면 가장 오래된 패치를 제거하는 FIFO를 사용한다.
- 후보 생성 시 활성 패치가 3개라면 다음 Round 직전에 FIFO로 빠질 가장 오래된 패치를 먼저 제외한
  `projected active set`을 사용한다. 이 집합을 기준으로 중복·충돌·무효 후보를 거른다.
- Round가 끝나면 캐릭터 transform·velocity, AirAttackToken·pending chord·DropkickRecovery, 손·Grab,
  Stun·Ragdoll, groggy stack, 충격, 소품·무기와 Hazard를 baseline으로 복원한다.
- 점수, MatchSeed, 선택 맵, 패치 이력과 활성 패치는 유지한다.
- 유지한 패치는 깨끗한 tuning baseline 위에 정해진 순서로 다시 적용한다.
- 이전 Round 입력·event가 다음 Round에 적용되지 않아야 한다.

### 6.4 초기 승인 Patch12

기존 `PATCH-PROT-001..008`의 Character 물리 조합에 다음 네 조합을 추가한다.

| Patch | Trigger → Effect | 사용자 문장 |
|---|---|---|
| `PATCH-PROT-009` | `TRG-WEAPON-SUPPLY-SCHEDULED` → `EFF-WEAPON-SUPPLY-DOUBLE` | `보급 시간이 되면 무기 두 개가 동시에 떨어집니다.` |
| `PATCH-PROT-010` | `TRG-WEAPON-SUPPLY-SCHEDULED` → `EFF-WEAPON-SUPPLY-SECOND-WAVE` | `보급 시간이 되면 잠시 뒤 무기가 한 번 더 떨어집니다.` |
| `PATCH-PROT-011` | `TRG-WEAPON-HIT-CONFIRMED` → `EFF-VICTIM-HELD-WEAPON-FORCED-DROP` | `무기로 공격을 맞히면 맞은 플레이어가 들고 있던 무기를 놓칩니다.` |
| `PATCH-PROT-012` | `TRG-WEAPON-HIT-CONFIRMED` → `EFF-ATTACKER-SOURCE-WEAPON-FORCED-DROP` | `무기로 공격을 맞히면 공격한 플레이어도 사용한 무기를 놓칩니다.` |

- `PATCH-PROT-009`는 원하는 batch를 별도 Weapon Instance 2개로 만들되 남은 capacity만 admission한다. 빈자리가 1개면
  1개, 0개면 0개를 Spawn하고 `CapacityLimited`를 기록하며 cap·backlog를 늘리지 않는다.
- `PATCH-PROT-010`의 두 번째 Wave는 첫 Base Supply 뒤 `START 6~10초`에 한 개를 다시 요청한다.
  그 시점 capacity가 없으면 `CapacityLimited`로 끝내고 queue·재시도하지 않는다.
- 승인 Patch12의 같은 Trigger를 공유하는 두 Patch는 모두 상호 배타다. retained active set은 Trigger당
  Patch Instance를 최대 하나만 가지며, 예를 들어 `001↔002`, `003↔004`, `005↔006`, `007↔008`,
  `009↔010`, `011↔012`를 동시에 활성화하지 않는다.
- Supply Patch는 Base Supply root에서만 발동하고 파생 Wave가 같은 Supply Trigger를 다시 만들지 않는다.
- Weapon Hit Patch는 Host가 ownership·rate·hit·dedupe를 확인한 실제 Weapon hit에만 발동하며
  Damage·Ammo·cadence를 바꾸지 않는다.
- `PATCH-PROT-011`은 victim의 모든 Held Weapon Instance를 강제 Drop한다. Main·Support가 같은 Instance면
  한 번만 처리하고 Held Weapon이 없으면 `NoEligibleTarget`이다.
- `PATCH-PROT-012`는 attacker가 해당 hit에 사용했고 Effect 시점에도 같은 attacker가 Held 중인 source
  Weapon Instance만 강제 Drop한다. 이미 놓였거나 owner가 바뀌었으면 `NoEligibleTarget`이다.
- 강제 Drop과 Supply의 파생 Event가 새 Weapon Hit 또는 Supply Trigger를 만드는 재귀 경로는 0개다.

### 6.5 콘텐츠 목표

| 단계 | 검증된 패치 조합 |
|---|---:|
| Prototype | 12개 |
| Alpha | 20개 |
| Steam 제품 통합 | 30개 |
| 1.0 | 40개 이상 |

`검증된 조합`은 문법상 가능한 수가 아니라 실제 2·3·4인 기능 시험을 통과한 조합 수다. Prototype의
첫 12개는 `UG-PATCH12-DESIGN`에서 catalog·충돌·후보·보급 규칙을 승인했고 `UG-PATCH12`에서 실제
선택·다음 Round 적용·supply·forced drop·reset·FIFO를 검증한다. Patch13..20은 이 결과 뒤에 확장한다.

---

## 7. InteractiveLobby와 경기 시작

### 7.1 Lobby 역할

- Lobby는 메뉴 배경이 아니라 같은 Controller로 즉시 노는 작은 3D 공간이다.
- 이동·Sprint·Jump·Punch·Air Kick·Dropkick·Grab·던지기·Ragdoll과 승인된 소품을 사용할 수 있다.
- 벽과 투명한 낙하 방지 Barrier를 두지 않는다.
- Lobby OOB는 점수·탈락 없이 1~2초 뒤 하늘 재투입으로 끝난다.
- Lobby 상태, 위치·속도·Grab과 소품 상태는 Match로 가져가지 않으며 Lobby는 Match용 groggy stack을 만들지 않는다.
- Ready한 Guest도 이동과 물리 장난을 계속할 수 있다.

### 7.2 Guest Ready와 Host Start action slot

Lobby의 같은 개인 action slot을 역할별로 다르게 사용한다.

- Guest에게는 `Ready / CancelReady` Button을 표시하고 `E` 또는 Cursor click으로 전환한다.
- NotReady Button은 중립색, Ready 확정 뒤 Button은 `ReadyTeal`로 바꿔 상태를 즉시 읽게 한다.
  색만 사용하지 않고 check icon과 `준비 완료 / 준비 취소` 문구도 함께 바꾼다.
- Host에게 Ready 상태와 Ready Button을 만들지 않는다.
- Host에게는 Lobby 진입 순간부터 같은 위치에 `Start` Button을 항상 표시한다.
- Host Start는 Mouse Cursor로 누르는 UI action이며 world object, `E` action 또는 손 Grab이 아니다.
- Start 조건을 만족하지 않으면 Button을 disabled로 표시하고 가장 우선인 이유를 가까이에 보여준다.

Start는 아래 조건을 모두 만족할 때만 활성화되고 AuthorityHost가 click 시점에 다시 검증한다.

1. Host를 포함한 총 참가자가 정확히 2~4명이다.
2. 모든 Guest가 active connection 상태다.
3. 모든 Guest가 Ready다.
4. 모든 Guest의 외형이 확정됐다.
5. Host의 외형도 확정됐다.
6. Lobby phase이며 다른 Scene 전환이 진행 중이지 않다.

Host 혼자, NotReady Guest가 한 명이라도 있는 상태, 연결이 끊긴 Guest가 남아 있는 상태,
Host 또는 Guest 외형이 처리 중인 상태에서는 Start request 수락이 0이어야 한다.

Guest의 명시적 Lobby Leave는 30초 grace 없이 slot을 즉시 제거한다. 예상치 못한 disconnect는 slot과
Player state를 30초 보존하고 Start를 차단하며, timeout 뒤 Lobby reservation을 제거한다. Host Leave·Loss는
Lobby를 포함한 전체 Session을 종료한다.

Lobby 경기 시작용 물리 `StartLever`는 제품에서 완전히 제거한다. P00의 `Crane control lever`는
경기 중 크레인 Hazard를 조작하는 별도 맵 장치이며 Lobby Start UI와 이름·권한·용도가 다르다.

### 7.3 Lobby Cursor Mode

- `Esc`를 누르면 Lobby Cursor를 열고 local 이동·손 입력을 neutral로 만든다.
- Cursor가 열린 상태에서 다시 `Esc`를 누르면 Cursor를 닫고 캐릭터 조작으로 돌아간다.
- Cursor가 열려 있어도 AuthorityHost simulation, 다른 플레이어의 물리와 공용 Camera는 계속된다.
- Cursor 진입은 Pending·GrabSeek·Grabbing을 비타격 취소하고 추가 Throw·Strike impulse를 만들지 않는다.
- Cursor를 닫을 때 LMB/RMB가 held면 모든 Mouse button up을 확인할 때까지 손 입력을 재무장하지 않는다.
- 재무장 대기 중 held button이나 button-up을 새 Punch·Grab으로 해석하지 않는다.

### 7.4 Match 진입과 재경기

Host Start가 수락되면 입력을 잠그고 짧은 `LobbyLaunchSequence`를 실행한 뒤 내부 호환 맵 풀에서
맵 하나를 무작위 선택한다. 실패하면 Match로 이동하지 않고 Lobby에서 Guest를 NotReady로 되돌린다.

Match Scene 활성화 후 별도 3초 `RoundCountdown`을 실행한다. Lobby 전환 연출과 RoundCountdown을
같은 이름으로 부르지 않는다.

MatchResult 뒤에는 같은 Session의 Lobby로 돌아온다. Guest는 NotReady, Host는 다시 고정 Start
action slot 상태가 되며, 조건을 다시 만족해 Host가 Start를 눌러야 다음 Match가 시작된다.

MatchResult용 persistent panel은 없다. Match가 정상 종료되면 같은 Lobby로 전환하고, Guest
Forfeit로 permanent participant가 1명만 남은 경우에는 score·Patch를 추가하지 않은 채 transient
`OpponentLeft`만 표시하고 같은 경로로 Lobby에 복귀한다.

---

## 8. 캐릭터 외형과 Preset

### 8.1 기본 캐릭터

- 공통 캐릭터는 흰색 무안면 이족형 `Hybrid Core MasterCharacter` 한 종이다.
- C1a v0.13의 큰 방향은 둥근 타원형 머리, 짧고 넓은 몸통, 낮은 중심, 짧고 굵은 limb다.
- 배만 불룩한 체형, 긴 일반 인간형 비율과 별도 가시 Hand Mesh는 사용하지 않는다.
- 정확한 비율·Collider·reach·최종 Mesh는 C1b 이후 별도 Gate에서 승인한다.

### 8.2 직접 그리기와 치장

- `C`로 Lobby 어디서든 보호된 CharacterCustomizer에 진입한다.
- Brush·Erase와 게임 내부 색상만 사용하고 파일·clipboard image·URL·Sticker를 입력받지 않는다.
- 게임 제공 3D 치장은 authored 고정 색상·고정 크기를 사용한다.
- 고정 slot이나 부위별 금지 구역 없이 전신 외부 표면 어디든 위치·3축 회전한다.
- 중첩, 치장끼리의 겹침과 Character Mesh의 시각적 관통을 허용한다.
- 사용자 scale 조절은 제공하지 않는다.
- 치장은 gameplay collider·mass·hitbox·reach·Camera bounds와 능력치를 바꾸지 않는다.
- Alpha Cosmetic catalog는 `EyeSet`·`Mustache`·`Headwear`의 placeholder 대표 1개씩 또는 같은
  기능 범위를 검증하는 동등 최소 game-authored 집합이면 충분하다. 최종 조형 수량과 제품 품질
  catalog는 post-Alpha다.

### 8.3 Local Preset과 P2P 동기화

- 사용자는 local device에 최대 10개의 AppearancePreset을 저장·불러오기·덮어쓰기·삭제한다.
- Preset save는 임시 파일 작성과 교체를 포함한 local atomic save로 처리해 중단 시 기존 정상본을 보존한다.
- Preset을 불러오면 같은 frame의 local Preview에 적용되고 Guest라면 NotReady가 된다.
- `ApplyAndReturn`은 bounded appearance source를 AuthorityHost에 제출한다.
- Host는 Brush source, 색상, game catalog 치장, instance 예산과 금지된 외부 입력 여부를 검증한다.
- 검증 성공 시 Host가 승인된 appearance source와 revision을 다른 Peer에 P2P relay한다.
- 실패하면 해당 플레이어만 안전한 기본 외형으로 확정한다.
- 별도 DB, blob store, upload URL, bake worker와 Backend appearance pipeline은 사용하지 않는다.
- Ready와 Start 판단은 Host가 확정한 외형 상태만 사용한다.

---

## 9. 맵과 환경 기믹

### 9.1 공통 맵 계약

- 2·3·4인은 같은 `MapDefinition`, geometry, PlayBounds, Recovery, Hazard와 Camera profile을 사용한다.
- 인원수에 따라 달라지는 것은 검증된 SpawnPoint 사용·Player 배정과 승인 Weapon supply `START`
  profile뿐이다.
- 공식 맵은 OOB, 고유 LethalHazard와 보조 DisplacementHazard를 제공한다.
- 맵 장치는 손으로 잡을 수 있지만 Lobby Start UI와 혼동되는 generic start lever를 사용하지 않는다.
- P00 `Construction Drop`의 Crane lever는 크레인 압착 Hazard를 조작하는 경기 장치로 유지한다.

### 9.2 공식 맵 목표

| 단계 | 공식 맵 목표 |
|---|---|
| Prototype | Greybox 1개 |
| Alpha | 제품 수준 1개 + Greybox 2개, 모두 2·3·4인 검증 |
| Steam 제품 통합 | 공식 맵 3개 |
| 1.0 | 공식 맵 6개 |

초기 테마 후보는 Construction Drop, Last Train, Compactor, Cargo Tilt, Factory Recall과 Tank
Rupture다. 이름과 시각 테마는 제작 Gate에서 바뀔 수 있지만 탈락·가독성 계약은 유지한다.

### 9.3 Workshop

1.0 Workshop 맵은 Steam Workshop과 공식 Editor를 사용한다.

- 승인된 prefab·data만 사용하고 실행 코드, DLL, native plugin과 새 network message를 금지한다.
- Host와 Guest가 같은 item identity·version을 확인한 뒤에만 시작한다.
- Workshop은 별도 제작자 Backend, 공개 matchmaking 또는 랭크를 요구하지 않는다.

---

## 10. 연결과 플랫폼 단계

### 10.1 Prototype

- 한 개발기에서 AuthorityHost와 2개 이상 Client process 검증
- Greybox Lobby·Map, Ground/Air 전투·Dropkick, Camera, 반복 무기 보급과 승인 Patch 12개의 plain-text 선택·실제 적용
- Character C1b/C2/C3와 무기 Grip Benchmark
- Steam 기능 없음

### 10.2 Alpha (`Vertical Slice`)

- LAN 또는 명시적으로 입력한 direct endpoint로 방장 PC의 AuthorityHost에 연결
- 신뢰된 개발·테스트 Network에서만 사용하며 민감한 계정 credential을 전송하지 않고 Internet 인증·암호화·NAT traversal 완료를 주장하지 않음
- 서로 다른 실제 PC에서 2인·3인·4인 전부 전체 흐름 검증
- 공개 discovery, 초대 코드, Steam auth, Steam Lobby, 친구 초대와 Steam P2P/SDR 없음
- Lobby, 외형 local save·Host 검증·P2P relay, Guest Ready·Host Start와 Match→Lobby 완료
- 제품 수준 맵 1개와 Greybox 2개, Patch 20개의 기능 검증
- 실제 Pistol·LongGun·Bat·Hammer 전투와 Alpha 안의 W1 입력 승인·구현
- Hybrid animation matrix와 brand-free 네 low-poly Weapon archetype의 2·3·4인 silhouette 검증
- 2·3·4인 반복 Supply Pulse·cap·Safe DropZone·OOB·SuddenDeath·reset과 Patch12 기능 검증
- Guest 30초 재접속, Host 종료 처리와 네트워크 진단
- InteractiveLobby는 gameplay·Ready·Start·Customizer 검증용 Greybox 품질로 허용
- Cosmetic은 최소 placeholder catalog로 Paint·배치·저장·P2P relay 기능을 검증
- 사용자-facing 언어는 `Korean-only`(한국어 한 종)이며 Localization StringTable·fallback font와 MainMenu key help는 post-Alpha
- BGM은 0곡이고 기본 combat·weapon·environment SFX만 포함
- 별도 Backend·DB·blob·worker·Dedicated Server·container 0

Alpha 완료는 Steam 제품 통합 완료나 출시를 뜻하지 않는다.

### 10.3 G4 Steam 제품 통합

- Steam auth와 persona
- 검색 비노출 Steam Friends Lobby
- Steam 친구 초대
- Steam Networking Sockets P2P와 SDR
- Steam Lobby 참가 코드
- 실제 Windows Steam 계정 2·3·4인 검증

Steam 참가 코드는 별도 Backend에 저장하는 임의 code가 아니다. `SteamLobbyId`를 사람이 공유할
수 있는 형태로 가역 표현하고 checksum을 포함해 오타를 검출한다. Client는 code에서 LobbyId를
복원한 뒤 Steam Lobby membership과 Steam이 인증한 remote identity를 검증한다. Code 자체를
비밀 credential이나 권한 증명으로 취급하지 않는다.

### 10.4 1.0

- 공식 맵 6개, 검증된 Patch 40개 이상
- Steam Workshop Map Editor·구독·Host/Guest 콘텐츠 확인
- 온보딩, 설정, 오류 처리와 접근성 마감
- MainMenu key help, Localization StringTable·fallback font와 추가 언어
- Host-authoritative Steam P2P/SDR 유지

### 10.5 영구 비범위

- 공개 matchmaking, 공개 Lobby 검색, quick match
- Rank, MMR, leaderboard 기반 경쟁 진행
- 운영형 Dedicated Game Server와 Host Migration
- 5명 이상 플레이
- 자체 account/backend/database 서비스
- 게임 내 음성 채팅
- Console·mobile crossplay
- AI bot과 싱글플레이 캠페인
- 유료 능력치, 장비 파밍과 캐릭터 성장
- 실행 코드 기반 Workshop mod

위 항목은 “향후 검토”에도 두지 않는다. 다시 제안하려면 별도 제품 범위 변경과 사용자 승인이
필요하다.

---

## 11. UI, 아트, 오디오와 접근성

### 11.1 UI

- MainMenu는 Alpha에서 `Host Direct Session`과 `Direct Endpoint Join`을 주 행동으로 제공한다.
- G4 Steam build에서는 `Steam Lobby 만들기`, `Steam 친구 초대`, `Steam 코드로 참가`를 제공한다.
- Lobby 중앙은 실제 3D play view를 우선하고 맵 선택 UI를 표시하지 않는다.
- Guest action slot은 Ready, Host action slot은 처음부터 Start다.
- Start disabled reason은 참가자 수, Guest 연결·Ready·외형과 Host 외형 상태 중 실제 원인을 표시한다.
- `TabOverlay`는 Match 점수와 활성 패치만 표시한다.
- Settings에서 `TabOverlayMode = Hold | Toggle`을 선택하며 기본값은 Hold다.
- Alpha Match의 persistent timer·alive·ammo·killfeed·result panel은 각각 0이다.
- Local Esc menu를 제외한 Player-facing Match gameplay UI는 transient `3·2·1`, Round 사이의 평문
  Patch 선택·결과, transient `OpponentLeft`·`HostLoss`·오류와 on-demand Tab score·active Patch뿐이다.
- Ammo, FireMode, Projectile, Supply와 Patch 진단은 Alpha developer debug에서만 표시하고 Player HUD에는 0이다.
- Match `Esc`는 local-only non-pausing menu이며 local gameplay Input neutral과 close 후 Mouse all-up rearm을 사용한다.
- Alpha Patch 선택 화면은 Trigger·Effect 평문 후보, 남은 시간, 결과와 활성 목록만 제공한다.
- 반복 Supply와 Patch09..12의 기능 상태는 Alpha developer debug와 between-round Patch 결과로만 확인하고 전용 Player HUD·연출을 만들지 않는다.
- 최종 Patch icon·animation·VFX·SFX·layout은 Alpha 범위에 포함하지 않는다.

### 11.2 아트와 오디오

- 캐릭터는 부드럽고 읽기 쉬운 무안면 paint canvas다.
- 플레이어 식별은 색상만 사용하지 않고 marker·outline·label을 함께 쓴다.
- 위험 구간은 색, 형태, 움직임과 경고음으로 함께 알린다.
- Punch, Grab, 무기, 충격과 추락은 서로 구분되는 feedback을 가진다.
- Weapon visual은 기능 ID를 유지한 채 M1911-inspired Pistol, AK-47-inspired LongGun, baseball Bat,
  construction sledgehammer로 구분한다. 실제 모델명·제조사명·logo·각인은 사용자에게 노출하지 않는다.
- Low-poly silhouette는 공용 Camera에서 Pistol의 한손 짧은 body, LongGun의 긴 양손 body, Bat의
  tapered barrel과 Sledgehammer의 큰 head를 서로 구분하게 한다.
- Hybrid presentation은 locomotion/jump, 좌우 Punch·Air Kick, Dropkick과 별도 non-Down Recovery,
  Grab/release Throw(별도 Lift 조작0), Firearm forward-arm Grip+physics recoil, Melee swing와 Ragdoll/shared GetUp을 포함한다.
  DropkickRecovery와 DownEpisode는 같은 GetUp 시각 모션을 사용할 수 있지만 gameplay state는 합치지 않는다.
- 패치 전용 icon·animation·VFX·SFX와 보급 전용 완성 연출은 Alpha 기능 검증 뒤 semantic event를 사용해 후속 제작한다.
- Alpha Audio는 BGM 0곡과 기본 combat·weapon·environment SFX만 사용한다. UI·Patch·Supply 전용
  audio polish와 Music은 post-Alpha다.
- 탈락은 비현실적이고 비폭력적으로 표현한다.

### 11.3 접근성과 설정

Alpha 사용자-facing Text는 한국어 한 종이다. Localization StringTable, 추가 언어와 fallback font는
post-Alpha이며 Alpha 완료 조건이 아니다. MainMenu key help도 post-Alpha로 미룬다.

- Alpha Setting은 명시적으로 승인된 Tab Hold/Toggle만 제공한다.
- Player Identity·Ready·Down·Hazard는 색만으로 구분하지 않고 shape·label·motion·기본 SFX 중
  해당 상태에 맞는 보조 신호를 사용한다.
- 키 재지정, UI Cursor 감도·scale, Camera shake·motion/effect 강도, 자막, 별도 색각 marker,
  패치 문장 재확인과 Master/SFX/UI/Music volume control은 post-Alpha에서 재분할한다.

Alpha는 BGM과 사용자-facing audio channel control이 0이고 승인된 기본 combat·weapon·environment SFX를
고정된 개발 mix로 사용한다.

---

## 12. 제품 요구사항 기준선

| ID | 요구사항 | 목표 단계 |
|---|---|---|
| `PRD-F-001` | Match는 총 2~4인이며 2·3·4인을 각각 검증한다. | Alpha |
| `PRD-F-002` | WASD, Left Shift Sprint, Space와 Ground/Air context의 좌우 tap·hold·dual chord input을 Lobby·Match에서 제공한다. | Prototype |
| `PRD-F-003` | Ground tap은 좌우 Punch, Air single tap은 chord close 뒤 좌우 Kick, Air dual down-edge chord는 즉시 Dropkick, chord 전 hold threshold는 Grab이며 episode당 Air attack은 1회다. | Prototype |
| `PRD-F-004` | AuthorityHost가 실제 Down/Ragdoll 진입별 groggy stack과 다방향 회복을 판정하되 DropkickRecovery/tumble은 Down이 아니며 Round reset에서 모두 baseline으로 복원한다. | Prototype |
| `PRD-F-005` | 한 개의 Host 계산 SharedGameplayCamera를 플레이어·관전자가 사용한다. | Prototype |
| `PRD-F-006` | OOB와 맵 고유 LethalHazard가 모두 기본 탈락 경로로 성립한다. | Prototype |
| `PRD-F-007` | Round는 60초·Sudden Death를 사용하고 4점 선취로 Match 승자를 정한다. | Prototype |
| `PRD-F-008` | 2인 Round 패자 또는 3·4인 최초 탈락자가 승인 Patch12의 평문 Trigger와 Effect를 골라 다음 Round 전역 패치를 만들고 실제 적용 결과를 확인한다. | Prototype |
| `PRD-F-009` | 활성 패치는 최대 3개이며 FIFO로 만료된다. | Prototype |
| `PRD-F-010` | Round reset은 AirAction·groggy, Incoming/Loose/Held/Spent Weapon, Ammo·Projectile·Recoil/Spread·Supply schedule·Hazard를 복원하고 점수·seed·map·patch를 보존한다. | Prototype |
| `PRD-F-011` | Lobby는 본게임 Controller, Sprint, 물리 장난과 무점수 하늘 재투입을 제공한다. | Alpha |
| `PRD-F-012` | Guest에게 Ready를, Host에게 Ready 없이 같은 slot의 상시 Start Button을 제공한다. | Alpha |
| `PRD-F-013` | 총 2~4명, 모든 Guest 연결·Ready·외형 확정과 Host 외형 확정일 때만 Start를 수락한다. | Alpha |
| `PRD-F-014` | Host 혼자 또는 NotReady·단절·외형 처리 중 Guest가 있으면 Start 수락은 0이다. | Alpha |
| `PRD-F-015` | Lobby StartLever를 사용하지 않으며 P00 Crane lever는 별도 경기 Hazard control로 유지한다. | Alpha |
| `PRD-F-016` | Lobby Esc Cursor와 Match local-only non-pausing menu를 제공하고 local input neutral·held Mouse all-up 이후 Hand/Weapon rearm을 적용한다. | Alpha |
| `PRD-F-017` | C로 Lobby 어디서든 보호된 CharacterCustomizer에 들어간다. | Alpha |
| `PRD-F-018` | 외형 Preset은 local atomic save하고 Host가 source를 검증해 P2P relay한다. | Alpha |
| `PRD-F-019` | 외부 이미지·사용자 scale 없이 최소 placeholder catalog의 고정 크기 3D 치장을 전신에 자유 배치한다. | Alpha |
| `PRD-F-020` | AuthorityHost가 Lobby·Match·Kick·Dropkick·무기·점수·패치와 Scene을 최종 판정하고 Animation root motion은 권한을 갖지 않는다. | Alpha |
| `PRD-F-021` | Alpha는 LAN/direct endpoint로 실제 PC 2·3·4인 전체 흐름을 Greybox Lobby·한국어·기본 SFX 범위에서 완료한다. | Alpha |
| `PRD-F-022` | 별도 Backend, Coordinator, DB, blob, bake worker, Dedicated Server와 container를 사용하지 않는다. | Alpha·제품 공통 |
| `PRD-F-023` | 네 brand-free Weapon, Pistol7 semi-auto·LongGun30 full-auto·reload0, Host Projectile·recoil/spread·Spent와 Air mapping을 보존하는 W1·반복 보급을 Alpha에서 완료한다. | Alpha |
| `PRD-F-024` | 정상 MatchResult 또는 1명 잔존 `OpponentLeft` 뒤 persistent result panel 없이 같은 Lobby로 돌아가 Guest NotReady와 Host Start Gate를 다시 거친다. | Alpha |
| `PRD-F-025` | 2·3·4인은 같은 map geometry·Bounds·Hazard를 사용한다. | Alpha |
| `PRD-F-026` | persistent Match HUD 없이 Settings의 Hold/Toggle에 따른 Tab만 점수·활성 패치를 표시하며 Ammo는 developer debug에만 둔다. | Alpha |
| `PRD-F-027` | G4에서 Steam auth·친구 Lobby·친구 초대·P2P/SDR를 통합한다. | G4 |
| `PRD-F-028` | Steam code는 SteamLobbyId의 checksum 포함 가역 표현이며 별도 Backend를 사용하지 않는다. | G4 |
| `PRD-F-029` | 공개 matchmaking·rank·MMR 경로를 제품과 향후 계획에 두지 않는다. | 전 단계 |
| `PRD-F-030` | Workshop은 승인 data/prefab만 사용하고 Host·Guest 콘텐츠 확인 뒤 시작한다. | 1.0 |
| `PRD-F-031` | 예상치 못한 Guest disconnect는 30초 동안 neutral·physical·vulnerable 상태를 보존하고 명시적 Leave/timeout은 Forfeit한다. Forfeit는 PatchAuthor가 아니며 1명만 남으면 score·Patch 없이 Lobby로, Host Leave·Loss는 Session 종료로 수렴한다. | Alpha |

---

## 13. 품질 Gate

- 2인, 3인, 4인 각각 Lobby→Match→Lobby 전체 흐름을 완료한다.
- Host 혼자, NotReady·단절 Guest와 외형 처리 중 상태의 모든 Start 시도가 거부된다.
- Left Shift Sprint가 Lobby·Match에서 동작하고 Stamina UI·상태가 생기지 않는다.
- 반복 Down/Ragdoll이 같은 Round에서 groggy를 늘리고 다음 Round에 stack 0으로 돌아간다.
- Grab 시도 전에 Punch가 발생하지 않는다.
- Ground L/R quick tap은 해당 손 Punch, Airborne single quick tap은 chord close 뒤 해당 발 Kick이며 chord 전 hold threshold는 Grab이다.
- Airborne dual-click은 승인 chord 안에서 Dropkick 한 번만 만들고 AirAttackToken은 episode당 공격 1회로 제한된다.
- DropkickRecovery·physics tumble은 DownCount·groggy·`TRG-DOWN-EPISODE-START`를 만들지 않는다.
- Kick·Dropkick hit는 `PATCH-PROT-003..004`만 적용할 수 있고 Weapon Patch11·12를 발동하지 않는다.
- Animation은 승인 Hybrid matrix를 표시하되 gameplay root motion과 authority mutation이 0이다.
- 승인 Patch12의 평문 2×2 선택, timeout, 다음 Round 전원 적용, 최대 3개 FIFO가 2·3·4인에서 동작한다.
- 인원별 Supply `10/22/cap2`, `8/16/cap2`, `6/12/cap3`와 Patch09·10 batch admission,
  OOB next-pulse, SuddenDeath cancel, reset이 backlog 없이 Host·Guest에서 일치한다.
- Patch11·12는 Host-confirmed Weapon hit에서만 지정 Held/source Weapon을 강제 Drop하고 Damage·Ammo·cadence와
  파생 Trigger를 바꾸지 않는다.
- Patch 전용 최종 icon·animation·VFX·SFX·layout이 없어도 Alpha 기능 검증을 완료할 수 있다.
- Pistol은 accepted press당 1발·total7, LongGun은 valid hold full-auto·total30이며 reserve/reload가 없다.
- Ammo0 forced release·Spent deadline remove와 next-pulse replacement가 구분되고 Spent가 제거 전 cap을 차지한다.
- Host Projectile은 swept first-hit이며 pierce·ricochet·Client Ammo/Projectile/Hit authority가 0이다.
- Pistol recoil/accuracy와 LongGun deterministic cumulative bloom이 2·3·4인에서 역할을 구분하며
  Playing+SuddenDeath Fire와 RoundResult cleanup이 일치한다.
- 실제 총기·근접 무기 전투가 기본 손 입력, Round reset과 충돌하지 않는다.
- M1911/AK-47은 reference-only이며 사용자-facing 실제 모델명·logo·제조사 marking 없이 네 Weapon
  silhouette가 2·3·4인 Camera에서 구분된다.
- Lobby Cursor open/close 중 held Mouse가 의도하지 않은 Punch·Grab·Throw를 만들지 않는다.
- 외형 save 중 중단돼도 이전 local Preset이 손상되지 않는다.
- 잘못된 외형 source가 Host 검증을 통과하거나 다른 Peer에 relay되지 않는다.
- 120ms RTT와 순간 5% packet loss에서 핵심 이동·Grab·무기·탈락 상태를 계속 검증할 수 있다.
- Host 종료는 Host Migration을 가장하지 않고 모든 Guest를 명확히 Session 종료로 보낸다.
- Match의 persistent timer·alive·ammo·killfeed·result panel이 각각 0이고 Esc menu 외 gameplay UI가 transient
  countdown·between-round Patch·OpponentLeft/HostLoss/error와 on-demand Tab으로 제한된다.
- Match local-only menu 중 simulation은 계속되고 local gameplay Input은 Neutral이며 close 뒤 Mouse
  all-up 전 오발이 0이다.
- 명시적 Guest Leave는 grace를 건너뛰어 Forfeit하고, unexpected disconnect 30초 동안 Character는
  물리·피해·탈락·Camera 규칙을 유지하며 reconnect가 Alive/Spectator 상태로 수렴한다.
- Forfeit는 PatchAuthor가 아니며 permanent participant 2명 이상은 계속, 1명은 score·Patch 0으로
  `OpponentLeft` 뒤 Lobby 복귀, Host Leave·Loss는 Session 종료로 수렴한다.
- Alpha Lobby Greybox, 최소 placeholder Cosmetic, 한국어 단일 언어, BGM 0과 기본
  combat·weapon·environment SFX가 범위대로 검증된다.

---

## 14. 단계별 승인 사항

### Prototype·Alpha 중 확정할 것

- Punch/Grab threshold 120·150·180ms 중 최종 tuning 값
- DualClickChordWindow 60·80·100ms 중 최종값과 `START 80ms` 검증
- Air Kick·Dropkick impulse·knockback·air steer·DropkickRecovery의 최종 tuning
- Sprint multiplier와 가속 보정
- groggy base duration, per-entry increment와 cap
- SharedCamera damping과 2·3·4인 framing
- 승인 Patch12의 개별 물리 `START` tuning과 Patch13..20 확장 조합
- 반복 Supply profile은 승인 `START` 값으로 시험하고 최종 balance는 2·3·4인 Evidence 뒤 고정
- W1 Weapon input안, Airborne WeaponUse 허용 여부·별도 action/mode와 Drop·근접 공격 세부 규칙
- Pistol/LongGun fire cadence, Projectile speed·SphereCast radius·TTL, recoil magnitude/recovery,
  RecoilAccumulator·SpreadBloom 증가·상한·decay와 SpentPendingCleanup 2~4초 시작값
- C1b exact 캐릭터 비율·Collider·reach
- Alpha 공식 맵 1개와 Greybox 2개의 최종 승인

### 제품 후반에 확정할 것

- 최종 게임명과 브랜드
- Steam 가격과 수익 모델
- Steam transport wrapper의 정확한 version
- Workshop 신고·차단·추천 운영 정책

이 목록의 미결정 수치는 명시적 tuning·사용자 Gate 전까지 완료값으로 주장하지 않는다.

---

## 15. 승인 체크리스트

- [x] 2~4인 Host-authoritative 물리 난투와 4점 선취 규칙이 정의됐다.
- [x] Sprint, 손별 Pending 판별, groggy 누적과 Round reset이 정의됐다.
- [x] Ground Punch/Air Kick·Dropkick, hold Grab 우선순위, AirAttackToken과 no-Down recovery가 정의됐다.
- [x] Hybrid animation matrix와 gameplay root motion 0이 정의됐다.
- [x] Host Ready 제거, Guest Ready와 Host Start Button 조건이 정의됐다.
- [x] Lobby StartLever 제거와 P00 Crane lever의 분리가 정의됐다.
- [x] Esc Cursor close·복귀와 held Mouse rearm이 정의됐다.
- [x] Local atomic Preset, Host appearance 검증과 P2P relay가 정의됐다.
- [x] Alpha direct endpoint와 G4 Steam 제품 통합이 분리됐다.
- [x] 별도 Backend·DB·worker·Dedicated Server·container 사용 0이 정의됐다.
- [x] 실제 무기 전투와 W1 결정이 Alpha 범위에 포함됐다.
- [x] Pistol7 semi-auto·LongGun30 full-auto·reserve/reload0, Spent deadline·next-pulse replacement가 정의됐다.
- [x] Host swept Projectile과 bounded recoil·deterministic LongGun SpreadBloom의 Authority 경계가 정의됐다.
- [x] M1911/AK-47 reference-only low-poly archetype, baseball Bat, sledgehammer와 user-visible model name/marking 0이 정의됐다.
- [x] 사용자 노출 명칭 `패치`, 승인 Patch12와 Alpha plain-text 기능 범위, 후속 presentation 경계가 정의됐다.
- [x] 반복 무기 보급의 인원별 START, cap, 결정적 bag·Safe DropZone, OOB·SuddenDeath·reset 경계가 정의됐다.
- [x] 공개 matchmaking·rank·MMR이 현재·향후 범위에서 제거됐다.
- [x] 2·3·4인 검증이 모든 주요 Alpha Gate에 포함됐다.
- [x] persistent Match HUD 0, developer-only Ammo debug와 허용 transient/on-demand UI가 정의됐다.
- [x] Match local-only non-pausing menu와 Guest Leave·disconnect·Forfeit·HostLoss 경계가 정의됐다.
- [x] Alpha Lobby·Cosmetic·언어·Audio 품질 범위와 post-Alpha 항목이 정의됐다.
