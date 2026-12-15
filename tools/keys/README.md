# 发布签名密钥

`guage-release.pub` 是发布公钥的**留档副本**，内容必须与 `Updater/UpdateSignatureVerifier.cs` 里的 `PublicKeyV1` 完全一致。客户端只信任代码里的常量，本文件不参与验证。

对应私钥 `guage-release.key` 只存在于发布机，绝不提交。

## 核对方式

```
powershell -ExecutionPolicy Bypass -File tools\sign-release.ps1 -Action Verify -Zip guage-1.0.0.zip -PublicKey tools\keys\guage-release.pub
```

或直接跑单元测试：`ReleaseKeyFixtureTests` 用 v1.0.0 的真实签名做夹具，改公钥不改夹具会失败。

## 轮换

1. 生成新密钥对，新公钥填进 `PublicKeyV2`
2. 用新密钥签若干版本，客户端新旧公钥都接受
3. 确认旧版本覆盖完成后，把 V2 提为 V1、清空 V2
4. 同步更新本目录的 `.pub`，提交时说明轮换原因