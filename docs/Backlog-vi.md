# Backlog

### [Thấp] Dùng `NotFiniteNumberException` cho enum không hợp lệ

- **Vấn đề**: nhánh `default` ném `NotFiniteNumberException` (dành cho NaN/Infinity) thay vì `ArgumentOutOfRangeException`/`InvalidEnumArgumentException`.
- **Vị trí**: `TqkLibrary.FFmpegTransition/Transitions/CollapseTransition.cs:43,55`; `ExpandTransition.cs:43,55`
- **Vì sao**: kiểu exception gây hiểu nhầm.
- **Ngày ghi**: 2026-11-30

### [Thấp] Test dùng đường dẫn kiểu Windows

- **Vấn đề**: `".\\Resources\\..."` cứng dấu `\`; CI đang chạy `windows-latest` nên chưa lỗi, nhưng không chạy được trên Linux/macOS.
- **Vị trí**: `TqkLibrary.FFmpegTransition.Test/TransitionTest.cs:33,39,155-156`
- **Vì sao**: nên dùng `Path.Combine`.
- **Ngày ghi**: 2026-11-30
