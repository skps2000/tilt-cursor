# Tilt Cursor

A Windows cursor theme that leans into movement and settles when you stop. A steady pointing hand marks links. Toggle the theme and rotation independently. Turning the theme off restores your previous pointers.

마우스를 움직이면 진행 방향에 따라 기울고, 멈추면 제자리로 돌아오는 Windows 커서입니다. 검은색 몸체와 흰 테두리로 밝은 배경과 어두운 배경에서 모두 보이도록 만들었습니다.

![Illustrated motion preview](demo.gif)

[Download TiltCursor.exe](https://github.com/skps2000/tilt-cursor/releases/latest/download/TiltCursor.exe) · Windows 10/11 · MIT

**Updating from an earlier version?** Open the new EXE, then switch Cursor theme off and back on to refresh the cursor files.

## Quick start

Tilt Cursor follows the Windows display language at launch. It uses Korean on Korean systems and English everywhere else.

Open the EXE and turn on **Cursor theme**. **Tilt on movement** controls the background helper and its login shortcut. Close the window to keep the settings, or reopen it and turn the first switch off to restore your previous cursors. Turn it off before deleting the app. No admin privileges or internet connection required. This is an unsigned community utility.

![English settings window](settings.png)

## 사용법

실행할 때 Windows 표시 언어가 한국어면 한국어로, 그 외에는 영어로 표시합니다.

1. Windows 10 또는 11에서 TiltCursor.exe를 실행하세요. 첫 실행만으로 커서를 변경하지 않습니다.
2. **커서 테마**를 켜면 현재 계정의 일반, 링크, 텍스트, 크기 조절 4종, 대기, 백그라운드 작업 커서가 바뀝니다.
3. **이동 시 회전**을 켜면 일반 화살표가 움직일 때 기울어집니다. 링크 위에서는 검지로 가리키는 손 모양이 고정됩니다. 창을 닫아도 유지되며 다음 로그인 때 자동 시작합니다. 이 옵션만 끄면 회전 프로그램이 종료되고 로딩 애니메이션은 유지됩니다.
4. **커서 테마**를 끄면 이전 포인터로 돌아가며 자동 실행도 해제됩니다. 설정을 바꾸려면 같은 EXE를 다시 여세요.

## 저장 위치와 제거

현재 사용자에게만 적용됩니다. 관리자 권한과 네트워크 연결이 필요 없습니다. 프로그램은 포인터 좌표를 메모리에서 계산하며 이동 기록을 저장하거나 전송하지 않습니다. 자체 포인터를 쓰는 앱, 게임, 원격 데스크톱에서는 표시가 다를 수 있습니다.

- 커서와 회전 프로그램, 원래 설정 백업은 호환성을 위해 `%LOCALAPPDATA%\CodexBrowserCursor`에 저장됩니다. 백업은 PC마다 다르므로 공유하지 마세요.
- 설정은 `HKCU\Control Panel\Cursors`의 9개 항목에만 적용합니다. 회전을 켜면 시작프로그램 폴더에 `CodexBrowserCursor.lnk`가 등록됩니다.
- 제거하려면 먼저 테마를 끄고 원래 커서가 복구된 것을 확인하세요. 이후 EXE를 삭제할 수 있습니다. 같은 폴더를 쓰는 이전 버전이 없다면 해당 데이터 폴더도 지울 수 있습니다.
- 실행 파일에는 코드 서명이 없습니다. 신뢰할 수 있는 배포처의 체크섬과 파일을 비교하세요.

## Build

On Windows x64 with .NET Framework 4.8, Python 3.10+ and Pillow 10+, run `powershell -NoProfile -File .\build.ps1` in a clean checkout. The output is `build\TiltCursor.exe`. Only the build requires Python. The controls are in Korean. The cursor artwork is generated locally by assets.py.
