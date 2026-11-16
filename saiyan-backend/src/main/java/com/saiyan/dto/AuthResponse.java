package com.saiyan.dto;

import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.Setter;

/**
 * DTO trả về sau khi đăng nhập thành công.
 * Chứa JWT token và thông tin cơ bản để Unity hiển thị ngay.
 * KHÔNG bao giờ trả về password_hash.
 */
@Getter @Setter @AllArgsConstructor
public class AuthResponse {

    /** JWT access token — Unity cần lưu lại để gọi các API yêu cầu xác thực */
    private String token;

    /** Thời gian hết hạn token (milliseconds) */
    private long expiresIn;

    /** Tên đăng nhập */
    private String username;

    /** Tên nhân vật hiển thị trong game */
    private String characterName;
}
