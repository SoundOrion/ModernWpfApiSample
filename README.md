# ModernWpfApiSample (.NET 8)

WPF-UI + Generic Host + DI + typed HttpClient + Microsoft.Extensions.Http.Resilience + CommunityToolkit.Mvvm のサンプルです。

## 重要な修正

以前の版では WPF プロジェクトの名前空間を `ModernWpfApiSample.Wpf` にしていたため、NuGet パッケージの `Wpf.Ui` と名前解決が衝突しました。

この版では WPF プロジェクトの `RootNamespace` を `ModernWpfApiSample.Desktop` に変更しています。

```xml
<RootNamespace>ModernWpfApiSample.Desktop</RootNamespace>
```

## 実行方法

1. Visual Studio 2022 で `ModernWpfApiSample.sln` を開く
2. スタートアッププロジェクトを `ModernWpfApiSample.Wpf` にする
3. 復元・ビルド・実行

`global.json` は入れていないため、インストール済みの .NET 8 SDK を使用します。

## 構成

```text
src/
  ModernWpfApiSample.Wpf/             Presentation
  ModernWpfApiSample.Application/     Use cases and interfaces
  ModernWpfApiSample.Domain/          Domain models
  ModernWpfApiSample.Infrastructure/  API clients and infrastructure
```
