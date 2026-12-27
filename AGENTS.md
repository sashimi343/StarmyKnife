# StarmyKnife

文字列に対する様々な処理（変換、生成、バリデーション等）を行う Windows 向けのデスクトップユーティリティ（WPF、.NET 10）。
プラグイン機能を持ち、利用者は `StarmyKnife.PluginInterfaces`（NuGet パッケージ）を使って独自の処理を追加できる。
配布は GitHub Releases の ZIP（自己完結型とフレームワーク依存型）。

## 言語ポリシー

開発者 (Kohei Kakimoto) の母国語である日本語を主にしつつ、利用者向けのドキュメント等は英語も併用する。

| 実装箇所・内容 | 言語 |
|---|---|
| README（リポジトリ直下） | 英語 (`README.md`)、日本語 (`README.ja.md`) |
| `docs/`、`CHANGELOG.md`、GitHub Releases のリリースノート | 英語 |
| アプリの UI テキスト、コード中のコメント | 英語 |
| Gitコミットメッセージ | 英語 |
| Pull Requestのタイトル | 英語（※`CHANGELOG.md` の下書きの自動生成に使用するため） |
| Pull Requestの本文、Issue | 日本語（※開発者の母国語） |
| 上記以外 | 日本語 |

## ディレクトリ構成

| パス | 内容 |
|---|---|
| `src/StarmyKnife/` | WPF アプリ本体（Prism） |
| `src/StarmyKnife.Core/` | アプリの処理と組み込みプラグイン |
| `src/StarmyKnife.PluginInterfaces/` | プラグインのインターフェース（NuGet パッケージ。バージョンはアプリと独立） |
| `tests/` | xUnit のテスト |
| `docs/` | プラグイン開発ガイド |
| `scripts/Release.cs` | リリースの補助スクリプト（リリースのワークフローから使う） |

## 主要なコマンド

```pwsh
dotnet build StarmyKnife.slnx -c Release
dotnet test StarmyKnife.slnx -c Release --no-build
dotnet run scripts/Release.cs -- check   # リリースできる状態かの検査（バージョン、CHANGELOG.md）
```

## 守ること

- アプリのバージョンは `Directory.Build.props` の `Version`（4 桁）だけで管理する。各 csproj に `Version` / `AssemblyVersion` / `FileVersion` を書かない（`StarmyKnife.PluginInterfaces` の `Version` 上書きは除く）。通常の Pull Request ではバージョンも `CHANGELOG.md` も変更しない（リリース時にワークフローが更新する）
- `main` への直接の push はせず、ブランチを切って Pull Request でマージする（GitHub flow）
- Pull Requestを作成する際は `.github/pull_request_template.md` のフォーマットに従うこと
- Pull Requestのタイトルは、利用者から見た変更を英語の1文で書く（例: `Add a converter for quoted-printable encoding`、`Fix crash when the clipboard is locked`）。そのまま `CHANGELOG.md` の下書きになる
- Pull Requestには、変更種別のラベルを次のうち1つ付ける（`gh pr create --label <ラベル>`）。ラベルが `CHANGELOG.md` の分類になる。付与は任意で、付けなければ `Changed` に載る（利用者に見えない変更を載せないためには `internal` が必要）

  | ラベル | CHANGELOG の分類 | 判断基準 |
  |---|---|---|
  | `added` | Added | 新しい機能（ツール、組み込みプラグイン、オプションなど）の追加 |
  | `changed` | Changed | 既存の機能の動作・UI・使い勝手の変更や改善、依存する .NET やライブラリの更新のうち利用者に影響するもの |
  | `fixed` | Fixed | 不具合の修正 |
  | `internal` | （載せない） | 利用者に見えない変更（リファクタリング、テスト、CI、ドキュメントのみの変更、リリース用の Pull Request） |

  1つの Pull Request に複数の種別が混ざる場合は、Pull Request を分けるか、主な種別のラベルを付けてリリース時に `CHANGELOG.md` を書き分ける

## リリース

`Directory.Build.props` の `Version` がバージョンの正本、`CHANGELOG.md` がリリースノートの正本。タグはリリースの作成時にワークフローが作る。

1. Actions の **Prepare release** を `main` で実行し、バージョン（4 桁、例: `1.3.0.0`）を入力する。`prepare-release.yml` が次を行う
   - `scripts/Release.cs prepare` で、`Version` を更新し、前回のタグ以降にマージした Pull Request のタイトルとラベルから `CHANGELOG.md` の節の下書きを作る
   - `release/v<バージョン>` ブランチに push し、Pull Request を作る
2. Pull Request の CI で `scripts/Release.cs check --pr` がリリースできる状態か検査する（バージョンが既存のどのタグより大きくタグも無い、`CHANGELOG.md` に項目のある節がある）
3. `CHANGELOG.md` の節を利用者向けの文に直し（この節がそのままリリースノートになる）、README と `docs/` が追いついているか確認して、Pull Request をマージする
4. `main` への push で `release.yml` が動く。`v<バージョン>` のタグが既にあれば何もしない。無ければ検査、build / test、ZIP の作成を行い、GitHub Release を作る（このときタグが作られる）

- `CHANGELOG.md` の日付は準備ワークフローを実行した日。マージが遅れたら Pull Request で直す
- 準備ワークフローの実行後に `main` にマージした Pull Request は `CHANGELOG.md` に含まれないため、必要ならリリース用の Pull Request で追記する
- `release.yml` が失敗したらタグは作られないので、失敗したジョブを再実行する。コードの修正が必要なら `main` に Pull Request を出してマージすれば、同じバージョンで再度実行される

### リポジトリの設定

- **ラベル**: `added` / `changed` / `fixed` / `internal`
- **GitHub App**: 準備ワークフローが作る Pull Request で CI を動かすため、GITHUB_TOKEN ではなく App のトークンを使う（GITHUB_TOKEN による push や Pull Request の作成ではワークフローが起動しない）。D3Fragments と同じ App を使う
  - Repository permissions は Contents: Read and write、Pull requests: Read and write
  - Actions の Variables に `RELEASE_APP_CLIENT_ID`（App の Client ID）、Secrets に `RELEASE_APP_PRIVATE_KEY`（秘密鍵）を登録する
- **Ruleset**
  - `main`: Pull Request と、ステータスチェック `check-success`（`ci.yml`）を必須にする
  - `v*` タグ: 作成・更新・削除を禁止し、Bypass list に Admin ロールと上記の App を入れる。`release.yml` が App のトークンで Release を作り、そのときにタグが作られるため
- **Actions の Workflow permissions**: Read（各ワークフローで必要な権限だけを指定している）
