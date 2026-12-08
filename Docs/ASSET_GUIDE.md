# 그래픽·음악 교체 가이드

Office_Destruction의 그래픽, 캐릭터, 무기, 음악 및
효과음 교체를 위한 개발자 가이드입니다.

## 1. 작업 전 주의사항

- 프로젝트를 백업하고 Unity Play를 종료합니다.
- 한 번에 한 종류의 에셋만 변경합니다.
- 기존 .meta 파일과 GUID를 유지합니다.
- 백업 파일은 Assets 외부에 보관합니다.
- 외부 에셋의 배포 조건과 라이선스를 확인합니다.
- Play 중 생성된 Hierarchy 오브젝트의 수정은 저장되지 않습니다.

## 2. 주요 에셋 경로

기준 경로: `Assets/Office_Destruction/`

| 경로 | 용도 |
| --- | --- |
| Resources/OfficeAudio/Music | 기존 배경음악 |
| Resources/OfficeAudio/Sfx | 기본 효과음 |
| Resources/OfficeAudio/CombatRefresh | 전투 효과음 |
| Resources/OfficeAudio/CombatMix | 신규 음악 및 효과음 |
| Resources/OfficeCharacters | 캐릭터 카탈로그 |
| Resources/OfficeFloors | 층별 배치 프리팹 |
| Resources/OfficeLayouts | 이전 배치 및 복구용 JSON |
| Resources/OfficeIcons | 무기 아이콘 |
| Resources/OfficeSpace | 지구 텍스처 |
| Resources/OfficeMechs | 로봇 모델 |
| Resources/GameFont | 게임 내장 폰트 |
| Art/AdultCharacters | 성인 체형 캐릭터 |
| Art/KenneyMiniCharacters | 기존 캐릭터 원본 |
| Art/FloorMaterials | 사무실 공유 재질 |

## 3. 배경음악 교체

음악은 Resources 경로와 파일 이름을 기준으로 로드합니다.
현재 음악 로딩 우선순위는 CombatMix 및 OfficeAudio.cs를
확인하세요.

### 기존 음악 파일

| 파일명 | 기존 용도 |
| --- | --- |
| office1.mp3 | 1층 및 도입부 |
| office2.mp3 | 2층 |
| office3.ogg | 3층 |
| office4.ogg | 4층 |
| office5.mp3 | 기존 대표층 음악 |
| boss.wav | 대표전 |

### 교체 방법

1. 기존 음악을 Assets 외부에 백업합니다.
2. 동일한 이름과 형식의 음악으로 교체합니다.
3. 기존 .meta 파일은 유지합니다.
4. Unity Inspector에서 미리 듣기를 확인합니다.
5. Play를 다시 시작하여 재생을 확인합니다.

MP3, OGG, WAV 간 변경은 실제 파일 변환이 필요합니다.
확장자를 제외한 이름이 같은 파일을 중복 보관하지 않습니다.

### 음악 설정

관리 코드: `Scripts/Audio/OfficeAudio.cs`

- 배경음악 반복 재생
- Crossfade 전환
- 곡별 음량 보정
- 게임 설정의 음악 볼륨 및 음소거 연동
- 긴 음악의 Streaming 임포트 설정 확인

## 4. 효과음 교체

기본 경로: `Resources/OfficeAudio/Sfx/`

| 파일명 | 용도 |
| --- | --- |
| wood0~2 | 나무 타격 |
| metal0~2 | 금속 타격 |
| glass0~1 | 유리 파손 |
| swing | 무기 휘두르기 |
| shot | 총기 발사 |
| rocket | 로켓 발사 |
| explosion | 폭발 |
| thud, wall | 충격 및 피격 |
| combo, door | 콤보 및 문 개방 |
| win, lose | 승리 및 패배 |

CombatRefresh 및 CombatMix에 연결된 효과음은
기존 Sfx 파일보다 우선 사용될 수 있습니다.

실제 연결은 OfficeAudio.cs의 로딩 코드에서 확인합니다.

공통 효과음을 교체하면 해당 소리를 공유하는
다른 기능에도 영향을 줄 수 있습니다.

특정 공격의 소리만 변경하려면 별도 효과음 키를
등록하고 audioBus.Play 호출을 연결합니다.

초기 음원 도입용 Import-OfficeAudio.py는
일반적인 음원 교체 시 재실행하지 않습니다.

## 5. 캐릭터 모델 교체

현재 인간 캐릭터는 Quaternius의 성인 체형
저폴리곤 정장 모델을 사용합니다.

기존 Kenney 모델은 원본 에셋으로 보존합니다.

### 카탈로그

`Resources/OfficeCharacters/Catalog.asset`

- Male/Female 배열로 캐릭터 프리팹 관리
- 직급 및 인물 순번에 따라 모델 선택
- 이름과 성별 설정 유지

### 교체 방법

1. FBX, 텍스처, URP 재질을 임포트합니다.
2. 모델 크기와 방향을 맞춥니다.
3. 애니메이션을 연결한 프리팹을 생성합니다.
4. Catalog의 Male/Female 배열에 연결합니다.
5. Play를 재시작하여 외형을 확인합니다.

### 모델 연결 원칙

- 정면은 +Z, 위쪽은 +Y를 기준으로 합니다.
- 발이 바닥에 닿도록 피벗을 조정합니다.
- 기존 CharacterController와 충돌체를 유지합니다.
- 기존 AI, 체력, 공격 판정과 시각 모델을 분리합니다.
- 기존 손 뼈와 무기 손잡이 연결을 유지합니다.
- 공용 재질 수정 시 다른 캐릭터에 미치는 영향을 확인합니다.

### 애니메이션

관리 코드: `OfficeCharacterVisual`

기존 Legacy Animation 어댑터와 클립 이름을
확인하여 연결합니다.

- 대기
- 걷기
- 달리기
- 근접 공격
- 사격

Humanoid Animator 전용 모델은 별도 어댑터 수정이
필요할 수 있습니다.

캐릭터 프리팹 재생성 기능을 사용하기 전에는
수동으로 수정한 프리팹과 카탈로그를 백업합니다.

## 6. 사무실 및 층별 그래픽 편집

현재 스토리 모드는 총 6개 층으로 구성됩니다.

| 층 | 환경 |
| --- | --- |
| 1층 | 로비 |
| 2층 | 일반 사무실 |
| 3층 | 회의실 |
| 4층 | 임원 집무실 |
| 5층 | 이사회실 |
| 6층 | 대표실 |

### 편집 방법

Unity 메뉴:

`Tools > Office_Destruction > Floors`

해당 층을 Prefab Mode에서 편집합니다.

- W: 이동
- E: 회전
- R: 크기 조절
- Ctrl+D: 복제
- Ctrl+S: 저장

가구, 벽, 천장, 조명, 문, 시작점 등을 편집할 수 있습니다.

천장과 외벽은 편집 화면에서 숨길 수 있으며,
실제 게임의 충돌과 외형은 유지해야 합니다.

### 주의사항

- 플레이어와 적의 시작점을 가구 내부에 배치하지 않습니다.
- 이동 통로와 엘리베이터 접근 경로를 확보합니다.
- 가구 크기 변경 시 Collider와 길찾기를 확인합니다.
- 기존 적 시작점의 배열 순서를 유지합니다.
- 스토리 임무 오브젝트와 일부 지원 인원은
  실행 중 생성되므로 프리팹 편집만으로 변경되지 않습니다.
- 프리팹 이름, 경로 및 GUID를 유지합니다.

상세 편집 방법은
[VISUAL_FLOOR_EDITING.md](VISUAL_FLOOR_EDITING.md)를 참고합니다.

### JSON 배치 데이터

`Resources/OfficeLayouts/`

기존 JSON은 프리팹이 없는 경우의 복구용입니다.
정상 게임은 층 프리팹을 우선 사용합니다.

신규 배치 수정은 JSON이 아닌 프리팹에서 진행합니다.

## 7. 무기 및 아이콘 교체

### 무기 모델

일반 무기는 외부 CC0 모델과 프로젝트 자체 모델을 사용합니다.

모델 변경 시 다음 항목을 유지합니다.

- 무기 손잡이 위치
- 공격 및 조준 방향
- 공격 애니메이션
- 충돌 및 피해 판정
- 탄약 및 재사용 시간
- 특수 스킬 연결

장착 무기와 무한 모드 바닥 무기의 외형이
함께 적용되는지 확인합니다.

플레이어의 기본 근접 무기는 광선검입니다.
기존 방망이 모델은 적의 공격에도 사용되므로
임의로 삭제하지 않습니다.

### 무기 아이콘

`Resources/OfficeIcons/`

동일한 파일명으로 이미지를 교체하고
기존 .meta 파일을 유지합니다.

일부 특수 무기 아이콘은 코드로 생성됩니다.

관련 UI:
- WeaponHUD
- EquippedWeaponCard
- CompactHUD

## 8. 로봇 및 우주 연출

### 로봇 모델

`Resources/OfficeMechs/`

Quaternius Animated Mech Pack의 George 모델을 사용합니다.

- 스토리 대표 로봇
- 무한 모드 탑승 로봇
- 이동 및 공격 애니메이션
- 광선검 연결
- 기존 전투 Collider 유지

모델 교체 시 탑승 위치, 손 위치, 로봇 분리 연출,
공격 애니메이션 및 충돌 크기를 확인합니다.

### 지구 텍스처

`Resources/OfficeSpace/earth_daymap.jpg`

- Solar System Scope 제작
- CC BY 4.0
- 가로:세로 2:1 위경도 지도 사용
- 기존 제작자 표기 및 라이선스 유지

위성 공격의 지구 분리 연출과 로봇 붕괴,
대표 탈출 연출에 연결됩니다.

## 9. 그래픽 관련 주요 코드

기준 경로: `Assets/Office_Destruction/Scripts/`

| 파일 또는 클래스 | 담당 기능 |
| --- | --- |
| Office_DestructionGame.cs | 기본 인물 및 가구 생성 |
| OfficeCharacterVisual | 캐릭터 모델 및 애니메이션 |
| OfficeCharacterVisual.Hands | 무기 손 위치 연결 |
| OfficeFloorPrefab | 층 배치 및 충돌 정보 |
| OfficeFixedFloor | 프리팹 및 복구용 배치 로드 |
| Office_DestructionGame.PrefabFloors | 층 프리팹 연결 |
| Office_DestructionGame.Architecture | 건물 외관 |
| Office_DestructionGame.Elevator | 엘리베이터 |
| Office_DestructionGame.Combat | 무기 생성 및 전투 |
| Office_DestructionGame.Decoy | 미인계 더미 |
| Office_DestructionGame.Finale | 최종 보스 및 위성 연출 |
| Office_DestructionGame.SpaceDelivery | 우주 수송 및 로봇 투하 |
| OfficeBossRobot | 로봇 동작 |
| OfficeEarthVisual | 지구 외형 |
| OfficeRageAura | 대표 분노 효과 |
| OfficeBuildingCollapse | 건물 붕괴 |
| OfficeRocketTrail | 로켓 궤적 |
| OfficeBlastEffect | 폭발 효과 |
| OfficeAudio | 음악 및 효과음 |

기본 도형을 코드로 생성하는 기능은
FBX나 프리팹을 추가하는 것만으로 교체되지 않습니다.

생성 코드와 연결하고 기존 판정 루트를 유지해야 합니다.

## 10. 재질 및 이펙트 관리

- URP 호환 머티리얼을 사용합니다.
- 공유 머티리얼 변경 시 다른 오브젝트의 영향을 확인합니다.
- 시각 효과와 실제 충돌 판정을 분리합니다.
- 이펙트 생성 개수와 수명을 관리합니다.
- 일시정지, 층 이동, 사망 및 재시작 시 정리합니다.
- WebGL 환경을 고려하여 과도한 텍스처와 파티클을 피합니다.

## 11. 라이선스 및 출처

| 에셋 | 출처 | 라이선스 |
| --- | --- | --- |
| 기존 인간 모델 | Kenney Mini Characters | CC0 |
| 성인 체형 모델 | Quaternius | CC0 |
| 일부 무기 모델 | Quaternius Zombie Apocalypse Kit | CC0 |
| 로봇 모델 | Quaternius Animated Mech Pack | CC0 |
| 지구 텍스처 | Solar System Scope | CC BY 4.0 |
| 무기 아이콘 | Game-icons.net | 해당 라이선스 참고 |
| 음악 및 효과음 | AudioCredits 참고 | 음원별 확인 |

관련 자료:
- AudioCredits
- Art/CombatRefresh-LICENSES.md
- Art/Earth-LICENSE.md
- 각 에셋 폴더의 License.txt 및 출처 문서

새로운 에셋을 도입하면 제작자, 원본 주소,
라이선스 및 수정 내역을 기록합니다.

기존 에셋의 라이선스가 새 에셋에 자동으로
적용되는 것은 아닙니다.

## 12. 변경 후 검증 체크리스트

### 기본 검사

- [ ] Console 컴파일 오류 확인
- [ ] Missing Script 및 에셋 누락 확인
- [ ] 기존 GUID 및 참조 유지
- [ ] Play 재시작 후 정상 적용

### 그래픽 및 전투

- [ ] 이동, 점프, 달리기, 방어
- [ ] 캐릭터 및 무기 애니메이션
- [ ] 가구 충돌 및 파괴
- [ ] 적 이동과 길찾기
- [ ] 무기 교체 및 특수 스킬
- [ ] 엘리베이터 및 층 이동
- [ ] 대표전 및 로봇 연출
- [ ] 무한 모드 및 배경 전환
- [ ] 이전 오브젝트와 이펙트 정리

### 오디오 및 웹

- [ ] 배경음악 및 효과음
- [ ] 반복 재생 및 음악 전환
- [ ] 음량 설정 및 음소거
- [ ] Unity Editor Play
- [ ] WebGL Build And Run
- [ ] 브라우저 한글 및 UI 표시
- [ ] 브라우저 성능 및 메모리 확인

실제로 실행하지 않은 검사는 완료로 표시하지 않습니다.

## 관련 문서

- [README.md](../README.md)
- [유지보수 가이드](MAINTENANCE.md)
- [그래픽 편집 가이드](VISUAL_FLOOR_EDITING.md)
- [스토리 모드 기획서](STORY_MODE_PLAN.md)
