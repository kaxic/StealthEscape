# StealthEscape

監視ロボットの視界と足音の検知を避け、鍵を拾って研究施設から脱出する3Dステルスゲームです。遮蔽物や低い通路を使い、必要なときは囮で敵の注意を引きます。

v0.30では、施設の外観、装備と警戒のHUD、勝敗画面を更新しました。PlayerとEnemyに人型モデルとアニメーションを追加し、Enemyのランプの色で巡回・調査・追跡の状態が分かります。

v0.31では、2体の監視ロボットがそれぞれの経路を巡回します。警戒ゲージは2体のうち高い警戒度を表示し、どちらかが追跡に入ると発見を知らせます。

## 操作

| キー | 操作 |
| --- | --- |
| WASD | 移動 |
| 左Ctrl | しゃがむ |
| E | 鍵を持っているとき、近くの扉を開ける |
| G | 囮を投げる |
| R | 最初からやり直す |
| F3 | 2体の敵AIの状態を表示・非表示にする |

しゃがみ移動には、しゃがんだ姿勢を維持する簡易表現を使っています。

## Unityで開く

Unity Hubからこのリポジトリのルートを追加し、Unity 6.3 LTS（6000.3.28f1）で開きます。`Assets/Scenes/MainScene.unity` がメインシーンです。Built-In Render Pipeline、Input System、AI Navigation、TextMeshProを使用しています。

Windows版を作成する場合は、Build ProfilesでWindowsとx86_64を選択し、MainSceneを有効にしてビルドします。

## 使用素材

キャラクターとアニメーションはKenneyのAnimated Characters Protagonists（CC0）を使用しています。[同梱のライセンス](Assets/Art/Characters/Kenney/License.txt)
