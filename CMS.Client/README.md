# 介绍

```
cms 2.0 桌面应用
Ctrl+F12 打开控制台
```

- [在线文档](http://gitlab.cms.syc/cms/cms-electron)

### 安装

```
npm install
```

### 运行开发环境

```
npm run start
```

### 编译主应用

```
npm run build
参数说明：
.				                  打包目标在哪(相对路径，一般都默认当前文件夹)
--icon=                   设置打包的时候的图标
--overwrite --out=cms-app electron打包后存放运行文件的目录
```

### 关于打包

```
不能夸平台打包，只能在该平台上打包该平台的应用，
比如windows系统只能打包windows平台的，
不能在windows系统打包Mac或者Linux平台的应用

网上electron主要打包工具就这三个插件：
electron-forge：官方主推
electron-builder：功能强大
electron-package：使用最简单

最后项目选择使用electron-package
```

### preload.js 作用范围是哪里？

- [在线文档](https://newsn.net/say/electron-browserwindow-preloadjs.html)

```
在传统的electron程序中，大量的逻辑是写在renderer.js文件中的。
但是，后来随着electron的版本发展，逐渐出来了一种呼声：
就是要将node能力从renderer.js中分离出来。
让renderer.js回归传统js的功能。
这个时候，出现的新概念就是preload.js。
```

### 项目目录结构

```
|-- app-service // 后台服务程序代码都放这里
|-- app-web // 前端页面程序代码都放这里
|-- cms2.0 // electron打包后存放运行文件的目录
|-- electron_log // electron日志文件
|-- node_modules // electron依赖
|-- .gitignore // git忽略文件
|-- main.js // electron主程序入口
|-- package.json
|-- package-lock.json //
|-- preload.js //
|-- README.md // 说明文档
```

### 打包流程

- 1、修复 app-web/dist/config.json 里的 url：http://127.0.0.1:18000
- 2、npm run buildexplorer
- 3、npm run builddesktop
- 4、cms2.0：electron 打包后存放运行文件的目录

### 异常日志

```
./electron_log/2023-3-9/cms2.0/logs/main.log

<!-- [日期时间] [类型] 进程: details -->
[2023-03-09 14:02:24.950] [error] [app]render-process-gone: {"reason":"crashed","exitCode":-1073741819}
```

- render-process-gone: 渲染器进程意外消失时触发。

  details:

  - reason string - 渲染进程消失的原因。 可选值：
    - clean-exit - 以零为退出代码退出的进程
    - abnormal-exit - 以非零退出代码退出的进程
    - killed - 进程发送一个 SIGTERM，否则是被外部杀死的。
    - crashed - 进程崩溃
    - oom - 进程内存不足
  - launch-failed - 进程从未成功启动
  - integrity-failure - 窗口代码完整性检查失败
  - exitCode - 进程的退出代码

- child-process-gone：子进程意外消失时触发。

  details:

  - type string - 进程类型。 以下值之一：
    - Utility
    - Zygote
    - Sandbox helper
    - GPU
    - Pepper Plugin
    - Pepper Plugin Broker
    - Unknown
  - reason - 子进程结束的原因。 可选值：
    - clean-exit - 以零为退出代码退出的进程
    - abnormal-exit - 以非零退出代码退出的进程
    - killed - 进程发送一个 SIGTERM，否则是被外部杀死的。
    - crashed - 进程崩溃
    - oom - 进程内存不足
    - launch-failed - 进程从未成功启动
    - integrity-failure - 窗口代码完整性检查失败
  - exitCode - 进程的退出代码。
  - serviceName - 进程的非本地化名称。
    -name - 进程的名称。

- unresponsive： 网页变得未响应时触发。
  - unresponsive url: url
