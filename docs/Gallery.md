# Last Train · 화면 갤러리

[프로젝트 소개](../README.md) · [화면 갤러리](Gallery.md) · [구조와 검증](Architecture.md) · [코드 해설](Window.md)

## 12월 22일 · 같은 풍경에 다른 열차를 달리다

책을 읽을 때는 바퀴 소리만 작게 들렸으면 했다. 저녁에 작업할 때는 오히려 기차가 낮게 울리는 소리가 좋았다. 그래서 이번 버전에서는 열차 디자인과 주행음을 따로 고를 수 있게 했다.

![열차와 주행음 설정에서 야간 침대열차와 가벼운 주행음을 함께 선택한 화면](../assets/screens/train-sound-ko.png)

**설정 → 열차와 주행음**에서 열차 3종과 주행음 3종을 조합할 수 있다. 선택한 조합은 다음 실행 때도 유지된다.

| 클래식 | 야간 침대열차 | 고속열차 |
|---|---|---|
| ![클래식 객차](../assets/trains/classic.png) | ![두 줄의 불빛과 짙은 남색 차체](../assets/trains/sleeper.png) | ![유선형 고속열차](../assets/trains/express.png) |
| 도시마다 다른 색 띠 | 남색 차체와 두 층의 객실 | 긴 창과 낮은 전면부 |

### 주행음 비교

[주행음 3종 비교 파일 듣기 또는 다운로드](../assets/audio/rail-preview.mp3) · 각 6초, 구간 사이 0.5초

| 시작 | 설정 | 들리는 차이 |
|---|---|---|
| 0초 | 기본 | 일정한 간격으로 이어지는 바퀴 소리 |
| 6.5초 | 묵직하게 | 낮은 진동과 조금 느린 레일 이음매 소리 |
| 13초 | 가볍게 | 배경 소음을 줄이고 바퀴 소리만 작게 남긴 소리 |

앱에서 **5초 미리 듣기**를 누르면 타이머가 멈춰 있거나 소리가 꺼져 있어도 샘플을 들을 수 있다. 주행 내내 듣고 싶다면 **소리 켜짐**을 선택하면 된다. [영어 설정 화면](../assets/screens/train-sound-en.png) · [일본어 설정 화면](../assets/screens/train-sound-ja.png)

## 세 도시의 열두 풍경

첫 버전에서는 기차가 움직여도 창밖은 같은 장소였다. 이번에는 진행률에 따라 거리의 불빛과 건물, 강변까지 바뀐다. 출발 전 역 이름을 누르면 각 풍경을 미리 볼 수 있다. 미리보기를 마치고 출발하면 첫 역에서 시작한다.

| 뉴욕 | 서울 | 도쿄 |
|---|---|---|
| ![브루클린](../assets/routes/new-york/01-brooklyn.png)<br>브루클린 | ![홍대](../assets/routes/seoul/01-hongdae.png)<br>홍대 | ![아사쿠사](../assets/routes/tokyo/01-asakusa.png)<br>아사쿠사 |
| ![덤보](../assets/routes/new-york/02-dumbo.png)<br>덤보 | ![여의도](../assets/routes/seoul/02-yeouido.png)<br>여의도 | ![우에노](../assets/routes/tokyo/02-ueno.png)<br>우에노 |
| ![미드타운](../assets/routes/new-york/03-midtown.png)<br>미드타운 | ![서울숲](../assets/routes/seoul/03-seoul-forest.png)<br>서울숲 | ![긴자](../assets/routes/tokyo/03-ginza.png)<br>긴자 |
| ![맨해튼](../assets/routes/new-york/04-manhattan.png)<br>맨해튼 | ![남산](../assets/routes/seoul/04-namsan.png)<br>남산 | ![시바공원](../assets/routes/tokyo/04-shiba-park.png)<br>시바공원 |

v1.1.1에서 545×308로 잘라 쓰던 아홉 풍경을 각각 독립된 파노라마로 다시 제작했다. 총 12개 원본이 모두 1600×800 이상이며 실제 창과 고해상도 캡처는 각자 원본에서 직접 그린다.

위 이미지는 앱의 미리보기 화면이다. 세 노선 모두 실제 지하철 운행 정보와 무관한 가상 여행이다.

## 설정과 승차권

| 한국어 설정 | 집중 완료 |
|---|---|
| ![설정](../assets/screens/settings-ko.png) | ![승차권](../assets/screens/ticket-ko.png) |
