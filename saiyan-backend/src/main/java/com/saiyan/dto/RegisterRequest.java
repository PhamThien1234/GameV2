package com.saiyan.dto;

import jakarta.validation.constraints.*;
import lombok.Getter;
import lombok.Setter;

/**
 * DTO nhận dữ liệu đăng ký từ Unity.
 * Các annotation @NotBlank, @Email, @Size tự động kiểm tra dữ liệu đầu vào.
 */
@Getter @Setter
public class RegisterRequest {

    @NotBlank(message = "Tên người dùng không được để trống.")
    @Size(min = 3, max = 20, message = "Tên người dùng phải từ 3 đến 20 ký tự.")
    @Pattern(regexp = "^[a-zA-Z0-9_]+$",
             message = "Tên người dùng chỉ được chứa chữ cái, số và dấu gạch dưới.")
    private String username;

    @NotBlank(message = "Email không được để trống.")
    @Email(message = "Định dạng email không hợp lệ.")
    @Size(max = 100, message = "Email không được dài quá 100 ký tự.")
    private String email;

    @NotBlank(message = "Mật khẩu không được để trống.")
    @Size(min = 8, max = 100, message = "Mật khẩu phải từ 8 đến 100 ký tự.")
    private String password;

    /** Tên nhân vật hiển thị trong game. Không bắt buộc — mặc định là "Warrior". */
    @Size(max = 50, message = "Tên nhân vật không được dài quá 50 ký tự.")
    private String characterName;
}
