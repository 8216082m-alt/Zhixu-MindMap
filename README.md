# 枝序 · Zhixu MindMap

一款简体中文离线思维导图编辑器。适合整理课程笔记、拆分项目任务和梳理阅读大纲。

选中节点后按 **Ctrl + V** 粘贴截图，双击图片放大查看。

![节点插图示例](preview.png)

## 打开软件

从 [最新发布页](https://github.com/8216082m-alt/Zhixu-MindMap/releases/latest) 下载 .exe 文件，双击即可运行。支持 Windows 10 / 11 x64，需要 .NET Framework 4.6.2 或更高版本及 [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)。此版本未进行代码签名。首次启动会将内置组件释放到 %LOCALAPPDATA%\ZhixuMindMap，浏览器配置也保存在此处。

也可以下载发布页的 .html 文件，用浏览器打开，无需联网。网页和桌面版分别保存最近一张导图。切换设备或版本前请先保存 JSON 工程。

## 三步上手

1. 双击中心主题编辑标题。Tab 新增子主题，Enter 新增同级，Shift + Enter 在编辑时换行。
2. 把分支拖到另一主题上改变层级。空格折叠或展开，拖动画布平移，滚轮缩放。可在左下角搜索大纲。
3. Ctrl + S 保存可编辑的 JSON 工程。需要完整 PDF 时，先在布局中展开全部，再选择导出。

## 格式

- 导入 XMind、FreeMind、OPML、枝序 JSON、Markdown、TXT、CSV、DOCX、PPTX。文本文件请用 UTF-8。CSV 每行一条路径，每列一级，无表头。
- Office 文件按标题、段落或幻灯片提取文字。复杂关系线、附件、图像和原始样式会省略。最多支持 5,000 个主题，深度上限 100 层。
- 导出单页图像型 PDF、透明 PNG、JSON、Markdown 和 FreeMind。图片与 PDF 按当前折叠状态生成，大图建议按分支分别整理后导出。

## 从源码构建

Windows x64 上打开 PowerShell，在仓库根目录运行 ` .\build.ps1 `。脚本从 NuGet 获取指定版本的 WebView2 SDK 并校验 SHA-256，使用系统 .NET Framework 编译器生成 Zhixu.exe。运行 ` .\Zhixu.exe --self-test ` 可在当前目录创建独立测试配置、日志和 PDF。

## 第三方组件

JSZip、jsPDF、Microsoft WebView2 SDK 的许可及声明见 licenses 文件夹及 index.html 内嵌声明。

## v1.1.0 节点插图

选中主题后点「插入图片」，或按 Ctrl + V 粘贴截图，也可拖入图片文件。每个节点可放一张图。双击图片放大查看，双击文字编辑标题。「管理图片」可切换大小、替换或移除。支持 PNG、JPEG、WebP、BMP、GIF，动态图保留静态帧。单个文件最大 32 MB，保存时转换为 WebP，长边最多 2048 像素。

JSON 工程内嵌图片，PNG 和 PDF 输出可见节点的图片。Markdown 和 FreeMind 导出只保留文字层级。请用新版打开含图工程，升级前先在旧版中另存 JSON。

