package com.saiyan.dto;

import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotNull;
import lombok.Getter;
import lombok.Setter;

/**
 * DTO nhận kết quả chiến thắng từ Unity.
 * Unity gửi lên thời gian hoàn thành ván (tính bằng giây).
 * Server tự xử lý tăng win_count — Unity KHÔNG được gửi số chiến thắng.
 */
@Getter @Setter
public class RecordWinRequest {

    /**
     * Thời gian hoàn thành ván tính bằng giây.
     * Tối thiểu 30 giây để tránh cheat (server validate).
     */
    @NotNull(message = "Thời gian ván chơi không được để trống.")
    @Min(value = 30, message = "Thời gian chiến thắng phải lớn hơn 30 giây.")
    private Integer sessionDurationSeconds;
}
