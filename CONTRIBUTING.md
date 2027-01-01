# 贡献指南 / Contributions

- Edit the Chinese source and the matching row of src/en.tsv together. The separator is a tab. Matching is ordinal. Keep placeholders, protocol IDs and pipe-delimited fields intact. The build rejects unknown Chinese literals. A tilde followed by a caret encodes a line break. Handbook tildes are paragraph separators.
- Edit src/guide.en.txt and src/LocalStats.cs for handbook material. Never commit game resources or binaries. Any game access must stay limited to solo campaigns.
- Run build.ps1, tests/smoke.ps1, tests/compat.ps1 and both mock languages. Verify English and Chinese receipts and safety warnings. Do not attach raw logs, profile paths or saves.
- 中英文词条同步修改。不要改变游戏标识、占位符、通信字段或分隔符。提交前检查两种语言的操作、回执与提示。问题反馈请删除账号、私有路径和存档。
