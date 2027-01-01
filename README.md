# StealthEscape

監視ロボットとカメラの目をかいくぐり、研究施設から脱出する3Dステルスゲームです。2つのステージそれぞれで鍵を拾い、扉を開け、低い通路をしゃがんで出口へ向かいます。

[Windows版のリリースページ](https://github.com/kaxic/StealthEscape/releases/tag/v1.0.1) · [Windows x64版 ZIP](https://github.com/kaxic/StealthEscape/releases/download/v1.0.1/StealthEscape_v1.0.1_Windows_x64.zip)

![タイトル画面](docs/screenshots/Title.png)

## 遊び方

1. リリースページからWindows x64版のZIPをダウンロードして、フォルダーごと展開します。
2. 展開したフォルダーで `StealthEscape.exe` を起動し、`START GAME` を選びます。
3. 画面左上の目的表示をたどります。鍵とジャマーは近づいて拾います。

| 操作 | キー |
| --- | --- |
| 移動 | WASD |
| しゃがむ | 左Ctrl |
| 鍵を持って近くの扉を開ける | E |
| 囮を投げる | G |
| ジャマーを使う | H |
| ステージ1のクリア後にステージ2へ進む | N |
| 現在のステージをやり直す | R |
| 一時停止・再開、結果画面からタイトルへ戻る | Esc |
| 敵2体の状態を表示・非表示にする | F3 |

## ゲームシステム

- 敵は巡回し、プレイヤーの足音や囮の着地音を聞くと調査します。視界にとらえ続けると追跡します。しゃがむと足音の届く範囲と警戒度の上がり方を抑えられます。
- 監視カメラは左右を走査し、警戒度が最大になると敵に発見位置を知らせます。ジャマーはステージ内で拾って1回使え、カメラの走査と検知を5秒間止めます。
- 警戒ゲージは敵2体と監視カメラのうち最も高い値を表示します。ステージごとに遮蔽物、巡回経路、アイテムの配置が変わります。
- タイトルとステージには別々のBGMがあり、ステージでは足音、環境音、通知音が鳴ります。ポーズ中はゲームの進行と音声が止まります。

## ステージ

| ステージ1 | ステージ2 |
| --- | --- |
| ![ステージ1のゲーム画面](docs/screenshots/Stage01.png) | ![ステージ2のゲーム画面](docs/screenshots/Stage02.png) |

## 開発環境と使用技術

- Unity 6.3 LTS（6000.3.28f1）、C#、Built-In Render Pipeline
- Input System、CharacterController、AI Navigation（NavMesh）、TextMeshPro、AudioMixer
- Windows x86_64

## Unityで開く

Unity Hubでリポジトリのルートを追加し、Unity 6000.3.28f1で開きます。`Assets/Scenes/TitleScene.unity` を開くとタイトルからプレイできます。

Windows版をビルドする場合は、Build ProfilesでWindows x86_64を選択し、`TitleScene`、`MainScene`、`Stage02` をこの順で有効にします。

## 使用素材とライセンス

キャラクターとアニメーションはKenneyのAnimated Characters Protagonists（CC0）を使用しています。[同梱のライセンス](Assets/Art/Characters/Kenney/License.txt)

### 追加音源の出典（v0.36）

- BGM 2曲、施設の環境音、足音2種は[ChatGPT](https://chatgpt.com/)から取得したWAVです。
- アイテム取得、開錠、ジャマー使用、警報、クリア、ゲームオーバーの効果音6種は `StealthEscape_v036_SE.zip` から取り込んだWAVです。
