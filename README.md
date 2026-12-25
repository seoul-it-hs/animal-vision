# Animal.Vision

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ML.NET](https://img.shields.io/badge/ML.NET-3.0-0078D4?logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?logo=blazor&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green.svg)

**C# · .NET 8 · ML.NET(MobileNetV2 전이학습) · Blazor Interactive Server**로 만든 동물(고양이·강아지) 사진 분류 프로젝트입니다.  
실무 계층 분리 원칙(패키지 의존성 격리·하드코딩 배제·MSDN C# 컨벤션)을 지키면서도, C# 입문자가 전체 코드를 처음부터 끝까지 읽고 이해할 수 있도록 간결하게 설계했습니다.

![Animal.Vision 웹 실행 화면](docs/screenshot-web.png)

---

## 프로젝트 구조

```mermaid
flowchart TB
    subgraph APPS["실행 프로젝트 (NuGet 패키지 0개)"]
        direction LR
        TR["Animal.Vision.Trainer\n콘솔 학습 실행 앱"]
        WEB["Animal.Vision.Web\n순수 Blazor 웹 UI"]
    end

    ML["Animal.Vision.ML\nML.NET · TensorFlow · StbImageSharp 전담\nModels · Training · Prediction"]

    TR -.->|"ProjectReference"| ML
    WEB -.->|"ProjectReference"| ML
```

| 프로젝트 | 역할 | 직접 참조 NuGet 패키지 |
|---|---|---|
| **`Animal.Vision.ML`** | 데이터 모델(`record`), 이미지 검증(`StbImageSharp`), MobileNetV2 학습·평가, `PredictionEnginePool` 추론, `AddAnimalVision` DI 등록 | `Microsoft.ML`, `Microsoft.ML.Vision`, `Microsoft.Extensions.ML`, `SciSharp.TensorFlow.Redist`, `StbImageSharp` |
| **`Animal.Vision.Trainer`** | 데이터셋 경로 탐색 및 콘솔 학습·검증 실행 진입점 | **없음** (`Animal.Vision.ML`만 참조) |
| **`Animal.Vision.Web`** | 순수 Blazor Interactive Server UI (`IVisionPredictionService` 주입) | **없음** (`Animal.Vision.ML`만 참조) |

---

## 주요 기능

- **전이학습(Transfer Learning)**: `MobileNetV2` 기반 CPU 학습 (약 5~15초), 8:2 자동 분할(`TrainTestSplit`), `MicroAccuracy`·`MacroAccuracy`·혼동 행렬(Confusion Matrix) 출력
- **하이퍼파라미터 분리**: `TrainingOptions` 불변 `record`로 `Seed`, `TestFraction`, `Epoch`, `LearningRate`, `BatchSize` 범위 관리
- **스레드 안전 추론**: `PredictionEnginePool` 대여/반납(`try / finally`) 및 `watchForChanges: true`로 재학습 모델 자동 반영
- **순수 Blazor UI (직접 작성한 JS 0줄)**:
  - 클릭 및 드래그 앤 드롭 업로드 (최대 20MB, JPG/JPEG/PNG 실제 Decoding 검증)
  - 서버 저장 없는 Base64 즉시 미리보기 (`StateHasChanged`) 및 `Task.Run` 비동기 추론
  - 동물별 신뢰도 막대, 추론 시간(ms), 실시간 신뢰도 기준 슬라이더(50~99%, 기준 미만 시 `알 수 없음` 표시)
- **하드코딩 없는 설계**: Reflection 기반 `[Description]` 한글 표시 이름 조회, `Assembly` 기반 웹 프로젝트 경로 탐색, 모델 Schema(`GetKeyValues`) 기반 라벨 매핑

---

## 실행 환경 및 시작하기

### 요구 사항

- **OS**: Windows 11 / 10 (x64)
- **IDE**: Visual Studio 2022 (17.8+) 또는 Visual Studio 2026 (**ASP.NET 및 웹 개발** 워크로드)
- **런타임**: .NET 8 SDK / Runtime (x64), Microsoft Visual C++ x64 재배포 패키지

### CLI로 빠르게 실행하기

```bash
# 1. 저장소 클론
git clone https://github.com/seoul-it-hs/animal-vision.git
cd animal-vision

# 2. 솔루션 빌드 (x64)
dotnet build Animal.Vision/Animal.Vision.sln -p:Platform=x64

# 3. 모델 학습 및 테스트 이미지 검증 (model.zip 생성)
dotnet run --project Animal.Vision/Animal.Vision.Trainer -p:Platform=x64

# 4. Blazor 웹 앱 실행 (http://localhost:5188)
dotnet run --project Animal.Vision/Animal.Vision.Web -p:Platform=x64
```

### Visual Studio에서 실행하기

1. `Animal.Vision/Animal.Vision.sln`을 열고 상단 구성을 **`Debug` / `x64`**로 맞춘 뒤 빌드합니다. (`Ctrl + Shift + B`)
2. **`Animal.Vision.Trainer`**를 시작 프로젝트로 설정하고 실행합니다. (`Ctrl + F5`)
   - `Dataset` 사진으로 모델을 학습하고 `Animal.Vision.Web/MLModels/model.zip`에 저장한 뒤, `TestImages` 6장으로 판별 결과를 출력합니다.
3. **`Animal.Vision.Web`**을 시작 프로젝트로 설정하고 실행합니다. (`Ctrl + F5`)
   - 브라우저에서 `http://localhost:5188`이 열리면 `모델 준비 완료` 상태를 확인하고 `TestImages` 폴더의 사진을 선택하거나 끌어다 놓아 판별합니다.

### 학습 실행 출력 예시 (`Animal.Vision.Trainer`)

```text
=== [1/4] 경로 준비 ===
Dataset: C:\...\animal-vision\Dataset
Cache:   C:\...\animal-vision\Cache\Training
Model:   C:\...\Animal.Vision.Web\MLModels\model.zip

=== [2/4] 데이터 로드 ===
- Cat: 28장
- Dog: 28장
총 56장 (2개 클래스)

=== [3/4] 모델 학습 및 평가 ===
설정: Arch=MobilenetV2, Seed=42, Train=48장, Test=8장, Epoch=30, BatchSize=9, LearningRate=0.01
학습을 시작합니다...
...
학습 시간:     4.31초
MicroAccuracy: 75.00%
MacroAccuracy: 73.33%
LogLoss:       0.4821 (0에 가까울수록 좋음)
혼동 행렬 (행 = 실제 동물, 열 = 예측 동물)

Confusion table
          ||======================
PREDICTED ||      Cat |      Dog | Recall
TRUTH     ||======================
      Cat ||        2 |        1 | 0.6667
      Dog ||        1 |        4 | 0.8000
          ||======================
Precision ||   0.6667 |   0.8000 |

모델 저장 완료: C:\...\Animal.Vision.Web\MLModels\model.zip (21.8 MB)
저장된 클래스: Cat, Dog

=== [4/4] 저장된 모델 검증 ===
테스트 폴더: C:\...\animal-vision\TestImages (6장)
- cat_01.jpg -> Cat 95.07% (528.1 ms)
- cat_02.jpg -> Cat 99.50% (32.0 ms)
- cat_03.jpg -> Cat 99.98% (41.8 ms)
- dog_01.jpg -> Dog 92.68% (39.1 ms)
- dog_02.jpg -> Dog 99.24% (34.7 ms)
- dog_03.jpg -> Dog 63.94% (37.7 ms)
```

---

## 폴더 구성

```text
animal-vision
├─ Animal.Vision
│  ├─ Animal.Vision.sln
│  ├─ Directory.Build.props         ← 공통 빌드 설정 (net8.0, x64)
│  ├─ Animal.Vision.ML
│  │  ├─ Models/                    ← AnimalType, AnimalScore, PredictionResult, ImageData
│  │  ├─ Training/                  ← DatasetReader, ModelTrainer, TrainingOptions
│  │  ├─ Prediction/                ← IVisionPredictionService, VisionPredictionService, PredictionConverter, ImagePrediction
│  │  ├─ ImageValidator.cs
│  │  ├─ ModelConfig.cs
│  │  └─ VisionServiceExtensions.cs ← builder.Services.AddAnimalVision(modelFile)
│  ├─ Animal.Vision.Trainer         ← Program.cs, TrainingPaths.cs
│  └─ Animal.Vision.Web             ← Program.cs, WebFolders.cs, Components/, wwwroot/
├─ Dataset
│  ├─ Cat/                          ← 고양이 학습 사진 28장
│  ├─ Dog/                          ← 강아지 학습 사진 28장
│  └─ SOURCES.txt                   ← 이미지 출처
├─ TestImages/                      ← 시연용 미사용 테스트 사진 6장
└─ docs/
   └─ screenshot-web.png            ← 웹 UI 실행 화면 스크린샷
```

---

## 코드 읽기 추천 순서

처음 코드를 살펴볼 때는 아래 순서대로 읽으면 전체 데이터 흐름을 자연스럽게 파악할 수 있습니다.

1. **`Animal.Vision.ML/Models/`** — `AnimalType` → `AnimalScore` → `PredictionResult` → `ImageData` (도메인 모델)
2. **`Animal.Vision.ML/Training/` & `Prediction/`** — `TrainingOptions` → `DatasetReader` → `ModelTrainer` → `VisionPredictionService` → `VisionServiceExtensions` (학습·추론·DI)
3. **`Animal.Vision.Trainer/`** — `TrainingPaths` → `Program.cs` (콘솔 학습 실행 흐름)
4. **`Animal.Vision.Web/`** — `Program.cs` → `Components/Pages/Home.razor` & `Home.razor.cs` (웹 UI 연동)

---

## 새 동물 종류 추가하기

하드코딩이 없으므로 아래 3단계만으로 새 동물을 확장할 수 있습니다.

1. `Animal.Vision.ML/Models/AnimalType.cs`에 `[Description("표시 이름")]`과 함께 새 열거형 항목을 추가합니다.
2. `Dataset/{새 동물이름}` 폴더에 학습용 사진(JPG/PNG)을 넣습니다.
3. `Animal.Vision.Trainer`를 다시 실행해 모델을 재학습합니다. (`[3/4]`의 `저장된 클래스`에서 새 동물이 포함되었는지 바로 확인할 수 있습니다.)

> [!TIP]
> 콘솔 검증 단계(`[4/4] 저장된 모델 검증`)에서도 새 동물 판별 결과를 함께 확인하려면, `TestImages` 폴더 바로 아래에(동물별 하위 폴더 없이) 테스트 사진을 넣어 두세요. 파일 이름은 자유롭게 지정해도 되며, 모델은 파일 이름이 아닌 사진 내용으로만 판별합니다.

---

## 라이선스 및 출처

- **소스 코드**: **MIT License** — 자세한 내용은 [LICENSE](LICENSE)를 참고하세요.
- **샘플 이미지**: [Dataset/SOURCES.txt](Dataset/SOURCES.txt)에 각 사진의 출처를 기재했습니다.
