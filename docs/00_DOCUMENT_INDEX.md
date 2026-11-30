# Project Hotfix 문서 인덱스

| 항목 | 값 |
|---|---|
| 갱신일 | 2026-11-30 |
| 현재 목표 | 각자 집에서 친구 2~4명이 Steam으로 모여 하는 물리 파티 게임을 앞서 해보기(Early Access)로 출시 |
| 작업 순서 | [`ROADMAP_STEAM.md`](ROADMAP_STEAM.md)가 정한다. 9월 기준의 178개 작업 계획(`03_IMPLEMENTATION_PLAN.md`)과 추적 부록(`04_IMPLEMENTATION_TRACEABILITY.md`)은 2026-11-30에 삭제했다. 필요하면 Git 이력에서 볼 수 있다. |
| 충돌 처리 | 가장 최근의 명시적 사용자 결정 → `ROADMAP_STEAM.md` → 아래 설계 문서 순서로 우선한다. 설계 문서가 로드맵이나 최근 결정과 다르면, 그 부분을 작업할 때 설계 문서를 고친다. |

---

## 1. 문서 목록

| 문서 | 역할 | 최근 결정과 다른 부분 (작업할 때 고칠 것) |
|---|---|---|
| [`ROADMAP_STEAM.md`](ROADMAP_STEAM.md) | 출시까지의 단계, 결정된 것과 정할 것 | — |
| [`01_PRD.md`](01_PRD.md) | 제품 비전, 게임 규칙, 범위 | 공용 카메라 → 각자 3인칭 카메라. LAN 알파 후 Steam → 처음부터 Steam. 한국어만 → 한/영. 공개 매칭 없음은 유지 |
| [`02_SRS.md`](02_SRS.md) | 시스템 요구사항 | PRD와 같은 부분 |
| [`PATCH_DESIGN.md`](PATCH_DESIGN.md) | 패치 12개와 적용 규칙 | 공용 패치/개인 증강 방식이 로드맵 단계 5에서 다시 정해진다. 크기·질량·중력 변경 금지 규칙도 재검토 대상 |
| [`WEAPON_DESIGN.md`](WEAPON_DESIGN.md) | 무기 4종, 보급, 총기 규칙 | 입력 방식(W1) 미정 |
| [`MAP_DESIGN_GUIDE.md`](MAP_DESIGN_GUIDE.md) | 모든 맵의 공통 규칙 | 공용 카메라 절(9장) → 각자 3인칭 카메라 |
| [`MAP_P00_CONSTRUCTION_DROP.md`](MAP_P00_CONSTRUCTION_DROP.md) | 첫 맵 설계와 날짜별 결정 | 장치 좌표가 예전 8.8×6.2 m 기준. 옥상은 23×31 m로 커졌다 |
| [`UI_UX_FLOW.md`](UI_UX_FLOW.md) | 메인·로비·경기·꾸미기 화면 흐름 | 접속 화면이 IP 직접 입력 기준 → Steam 초대와 방 코드 |
| [`CHARACTER_TECHNICAL_SPEC.md`](CHARACTER_TECHNICAL_SPEC.md) | 캐릭터 비율, 리그, 꾸미기 기술 사양 | 본문의 C1B/r20 제작 절차는 지난 단계. 현재 몸은 r46(`BlenderSource/Characters/C1B-RW-046-slim-body`) |
| [`ART_DIRECTION.md`](ART_DIRECTION.md) | 아트 방향 | 캐릭터 절은 r16/r20 시기 기준 |

## 2. 이미지

| 파일 | 용도 | 지금 계약이 아닌 부분 |
|---|---|---|
| `assets/ui/main-menu-approved-v1.png` | 메인 메뉴 시각 언어 | 예전 버튼 문구와 네트워크 상태 표시 |
| `assets/ui/character-customizer-approved-v1.png` | 꾸미기 화면 정보 구조 | 크기 조절 도구, 캐릭터 비율과 손 모양 |
| `assets/ui/interactive-lobby-concept-v2.png` | 화면을 가리지 않는 로비 HUD 방향 | 물리 시작 레버, `[R] Ready`, 예전 시작 버튼 위치 |
| `assets/ui/private-lobby-approved-v1.png` | 색, 글꼴, 밀도 참고 | 고정된 로비 목록, 플레이어 카드, 시작 버튼 전체 |
| `media/p00_four_player_fight.webp` | README 첫 화면 | — |

## 3. 지난 기록

`artifacts/reports/`에는 9~10월 시제품 검토 보고서가 남아 있다. 설계 문서의 날짜별 결정이 이 보고서를 근거로 링크한다. 2026-11-30 정리에서 옛 캐릭터 버전의 미리보기와 증거 이미지, 옛 Blender 제작 스크립트, 옛 단계 검증 도구는 삭제했다. 모두 Git 이력에서 볼 수 있다.

타사 게임 화면이 들어간 참고 이미지와 영상은 저장소와 이력에서 모두 지웠다. 이런 파일은 앞으로도 저장소에 넣지 않고 로컬에만 둔다.
