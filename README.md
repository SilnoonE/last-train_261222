# Last Train
**Y Labs · Windows 집중 타이머 · 2026.12.22 업데이트 (KST) · v1.2.0**

퇴근하고 책 10쪽을 읽은 밤, 자소서 한 문단을 고쳐 쓴 밤, 기타 네 마디를 연습한 밤. 그 시간을 승차권 한 장으로 남기고 싶었다.

[직장인 편 쇼츠](https://www.youtube.com/shorts/twM-SPu1GSM) · [첫 버전 시연](https://youtube.com/shorts/OIP5bbRU1Dk) · [화면 갤러리](docs/Gallery.md) · [주행음 비교](assets/audio/rail-preview.mp3)

![서울 홍대 출발 화면](assets/screens/home-ko.png)

## 25분 동안 떠나는 여행

도시를 고르고 할 일을 하나 적은 뒤 출발하면 집중한 시간만큼 열차가 달린다. M 키로 창을 줄이면 작업 화면 한쪽에서 여행을 이어갈 수 있다. 목적지에 도착하면 할 일과 집중 시간이 적힌 승차권이 남는다.

| 뉴욕 | 서울 | 도쿄 |
|---|---|---|
| ![덤보](assets/routes/new-york/02-dumbo.png) | ![여의도](assets/routes/seoul/02-yeouido.png) | ![우에노](assets/routes/tokyo/02-ueno.png) |

**v1.2.0에서 추가한 기능** · 클래식, 야간 침대열차, 고속열차에 원하는 주행음을 조합할 수 있다. 설정에서 5초간 미리 듣고 고른 조합은 다음 실행 때도 유지된다.

## 저장소 안내

| 폴더 | 내용 |
|---|---|
| [assets](assets) | [도시별 풍경](assets/routes) · [열차](assets/trains) · [앱 화면](assets/screens) · [음원](assets/audio) |
| [docs](docs) | [화면 갤러리](docs/Gallery.md) · [구조와 검증](docs/Architecture.md) · [코드 해설](docs/Window.md) |
| [src](src) | [타이머와 기록](src/State.cs) · [풍경과 열차](src/Scenes.cs) · [글꼴](src/Typography.cs) |

Windows x64 · C# WinForms · .NET Framework 4.8 · 한국어, 영어, 일본어 지원

이 저장소는 개발 과정을 공유하기 위한 공개본이다. 제품 C# 코드의 49.1%를 담았으며 전체 앱 빌드에 필요한 비공개 리소스와 설치 코드는 포함하지 않았다.

한국어 화면에는 [엘리스 DX널리체](https://elice.io/ko/resources/brand)를 사용했다. 글꼴은 Elice Inc.의 SIL Open Font License를 따른다. 배경에는 AI로 제작한 일러스트를 사용했다.

## 피드백

책을 읽을 때와 작업할 때 어떤 열차와 주행음 조합이 편했는지 궁금하다. [Issues](https://github.com/SilnoonE/last-train_261222/issues)에 도시, 모드와 함께 의견을 남겨 주세요.

© 2026 Y Labs. All rights reserved.
