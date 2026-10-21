# AGENTS.md — 『ししとう』（TokyoGameJam2026）

このファイルは、このリポジトリで作業するAIエージェント（Codex等）向けの常設ルールです。
個別の作業内容は `CODEX_TASKS.md` を参照してください。

## プロジェクト概要

- 作品名：『ししとう』（四肢を回して闘う、ドット絵の2D物理演算格闘ゲーム）
- 公開先：unityroom（https://unityroom.com/games/shishito）、WebGL（PC・スマホのブラウザ）
- 現在の公開版：ver1.2.1（2026-10-20更新）。**公開中のゲームなので、挙動・バランスを変えない修正が原則。**
- エンジン：Unity 6（6000.3.17f1）／URP 17.3／2D Physics
- 主なパッケージ：Input System 1.19、TextMesh Pro、unityroom-client-library（スコア送信）
- 制作者：はる／ふぁんく／ぺん

### ゲームの仕組み

- 各キャラの四肢（BodyPart）に `Rigidbody2D.AddTorque` で回転力を加え、武器（AttackHitBox, Trigger）を相手の頭に当てる。
- 頭に当たる → KO（スロー演出・カメラ揺れ）→ 同じシーンを再読み込みして次ラウンド。先に3KOで勝利 → ResultScene。
- 頭以外に当たる → 部位破壊（黒くなり、回転力0.1倍）。`CharacterData.CanBreakParts == false` のキャラ（コウテイ）は無効。
- 操作：1P = WASD／2P = 矢印キー／コントローラー（左右スティック）／スマホはタッチボタン（MobileInputManager）。
- モード：`GameMode.VSPlayer`（同じPCで2人）／`GameMode.VSCPU`（CPU戦）。`GameMode.Online` は定義のみで未使用。
- CPU戦レート：PlayerPrefs `"Rating"`（初期値1500）。ResultSceneで更新し、unityroomのスコアボード **ID 2** に送信。
  CPUの強さ（回転力の倍率・入力間隔）は `AIController.Initialize` でレートから計算。

### シーン構成（Build Settings順）

LogoScene → TitleScene → ModeSelectScene → CharacterSelectScene → GamePlayScene → ResultScene
（StageSelectScene・UryuTestScene・Onlineプレハブ等の不要アセットは 2026-10-21 に削除済み）

### フォルダ

| パス | 内容 |
| --- | --- |
| `Assets/Member/Haruta/Scripts/` | ほぼ全体（各シーンManager、入力、AI、演出、UI） |
| `Assets/Member/Uryu/Scripts/` | 試合進行（BattleIntro, GameTimer, GameStock, StockManager） |
| `Assets/Member/Haruta/Character/` | キャラクターデータ（CharacterData ScriptableObject、8体） |
| `Assets/Member/Haruta/Prefabs/` | キャラ・カーソル・エフェクト・1P/2PRoot など |
| `Assets/Resources/` | Sprite / Sound（BGM・SE） |
| `Assets/Scenes/` | 本番シーン |
| `PressKit/` | メディア向け資料（コードではない。指示がない限り触らない） |

### 主要クラス

- `SceneManagerBase`：各シーンManagerの基底。フェード初期化、`IsMobile()`（WebGLではjslib経由で判定）。
- シングルトン（DontDestroyOnLoad）：`GameDataManager`（モード・選択キャラ・勝敗）、`StockManager`（ラウンド勝数）、`SceneChangeManager`、`FadeManager`。
- シーン内シングルトン：`GamePlaySceneManager`, `BattleIntro`, `GameStock`, `BattleUIManager`, `CameraEffect`。
- 入力：`IPlayerInput` を `HumanInputController` / `AIController` が実装し、`PlayerController.FixedUpdate` から呼ばれる。

## 作業ルール（必ず守る）

### 触ってはいけないもの

- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, `*.csproj`, `*.slnx`, `.vs/`（自動生成物）
- `*.meta` ファイルの GUID。**.meta を削除・再生成・改変しない**（参照が壊れる）。
- `.unity` / `.prefab` / `.asset` などのYAMLは、タスクで明示されない限り編集しない。Unityエディタ無しでの手編集は参照破損のリスクが高い。
- ゲームバランスに関わる値：`CharacterData` の `m_torque` / `m_canBreakParts`、`AIRatingManager` のレート増減式、`AIController` の強さ計算、ラウンド数（3KO）、制限時間（60秒）。
  → 公開中のランキングの公平性に影響するため、**変更が必要だと思っても実装せず提案に留める**。
- unityroom のスコアボードIDや認証設定（シーン内のUnityroomApiClient設定）。
- アセットの削除・移動。不要そうなものは「調査して報告」まで。

### コーディング規約（既存コードに合わせる）

- privateフィールドは `m_` プレフィックス + `[SerializeField]`。publicは読み取り専用プロパティで公開。
- インデント4スペース、Allmanスタイル（波括弧は改行）。
- コメントは日本語。区切りは既存の `// =============================` 形式。
- 文字コード：**UTF-8（BOMなし）・改行CRLF**。現在 `Assets/Member/Uryu/Scripts/*.cs` の4ファイルだけ Shift-JIS（CP932）なので、
  これらを編集する前に必ず `CODEX_TASKS.md` のタスク1（文字コード統一）を先に終わらせる。Shift-JISのまま UTF-8 として書き換えると日本語コメントが壊れる。
- 新しいパッケージ・外部ライブラリを追加しない。
- 旧Input（`UnityEngine.Input`）と Input System（`Gamepad`）が併用されている。どちらかに寄せるリファクタはしない。

### 動作確認について

- このエージェントは Unity エディタでのプレイ確認ができない前提。したがって
  - 変更は**コンパイルが通ることを目視で確実にできる範囲**に限る（存在しないAPI・型を使わない）。
  - 各タスクの完了報告に、人間がエディタで行う**手動確認手順**を必ず書く。
- WebGLビルド・unityroomへのアップロードは人間が行う。

### Git

- 作業ブランチ：`haru` で作業し、`main` には触れない（main へのマージは人間が行う）。
- 1タスク = 1コミット。コミットメッセージは日本語で、既存の書き方（例：「一部冗長性や問題の修正」）に合わせて簡潔に。
- push はしない。

### 完了報告のフォーマット

各タスクごとに以下を出力する：

```
## タスクN：<タイトル>
- 変更ファイル：
- 変更内容（要約）：
- 挙動への影響：なし／あり（ありの場合は具体的に）
- 手動確認手順：
- 懸念点・人間に判断してほしいこと：
```
