# Backlog

### [Cao] Số thực trong biểu thức filter định dạng theo culture hiện tại

- **Vấn đề**: chuỗi nội suy `{totalDuration.TotalSeconds}` dùng `CurrentCulture`; trên máy vi-VN/fr-FR thời lượng 1.5 giây thành `1,5`, mà dấu phẩy là dấu phân tách tham số trong biểu thức FFmpeg (`lt(T,1,5)`) nên filter sai hoặc lỗi.
- **Vị trí**: `TqkLibrary.FFmpegTransition/Transitions/ClockTransition.cs:24,31,37,44`; `CollapseTransition.cs:22-42`; `ExpandTransition.cs:22-42`; `CrossFadeTransition.cs:24`
- **Vì sao**: hiệu ứng hỏng tuỳ máy người dùng; cần format bằng `CultureInfo.InvariantCulture` (vd `FormattableString.Invariant`). Test hiện chỉ dùng thời lượng nguyên (1s, 2s) nên không bắt được.
- **Ngày ghi**: 2026-11-30

### [Vừa] Không kiểm `totalDuration`/`fps` hợp lệ

- **Vấn đề**: `MakeTransition` không chặn `totalDuration <= 0` hay `fps <= 0`; biểu thức chia cho `TotalSeconds` (chia 0) và `NbFrames((int)(TotalSeconds * fps))` ra 0/âm.
- **Vị trí**: `TqkLibrary.FFmpegTransition/Transitions/TransitionBase.cs:29-40`
- **Vì sao**: lỗi chỉ lộ ra khi ffmpeg chạy, thông báo khó hiểu.
- **Ngày ghi**: 2026-11-30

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
