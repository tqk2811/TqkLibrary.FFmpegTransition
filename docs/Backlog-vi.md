# Backlog

### [Thấp] Số frame fade cắt cụt bằng `(int)`, có thể ra 0

- **Vấn đề**: `NbFrames((int)(TotalSeconds * fps))` cắt phần lẻ: thời lượng ngắn (vd 0.03s ở 24fps, hoặc nửa thời lượng ở FadeInTwo) cho `nb_frames=0`; sai số dấu phẩy động (vd 2.9999...) hụt 1 frame.
- **Vị trí**: `TqkLibrary.FFmpegTransition/Transitions/CrossFadeTransition.cs:56,65`; `FadeInTwoTransition.cs:17-18`
- **Vì sao**: cần chốt quy tắc làm tròn (`Math.Round`/`Math.Max(1, ...)`), đổi số frame sinh ra so với hiện tại nên chưa tự sửa.
- **Ngày ghi**: 2026-12-06

### [Thấp] Test dùng đường dẫn kiểu Windows

- **Vấn đề**: `".\\Resources\\..."` cứng dấu `\`; CI đang chạy `windows-latest` nên chưa lỗi, nhưng không chạy được trên Linux/macOS.
- **Vị trí**: `TqkLibrary.FFmpegTransition.Test/TransitionTest.cs:33,39,155-156`
- **Vì sao**: nên dùng `Path.Combine`.
- **Ngày ghi**: 2026-11-30
