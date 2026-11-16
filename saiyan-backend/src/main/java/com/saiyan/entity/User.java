package com.saiyan.entity;

import jakarta.persistence.*;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;
import org.hibernate.annotations.CreationTimestamp;

import java.time.LocalDateTime;

/**
 * Entity ánh xạ với bảng `users` trong MySQL.
 * Lưu thông tin xác thực tài khoản: username, email, password đã băm.
 */
@Entity
@Table(name = "users", indexes = {
    @Index(name = "idx_username", columnList = "username"),
    @Index(name = "idx_email",    columnList = "email")
})
@Getter @Setter @NoArgsConstructor
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    /** Tên đăng nhập — duy nhất, 3-50 ký tự */
    @Column(nullable = false, unique = true, length = 50)
    private String username;

    /** Email — duy nhất */
    @Column(nullable = false, unique = true, length = 100)
    private String email;

    /** Mật khẩu đã băm bằng BCrypt — KHÔNG BAO GIỜ lưu plaintext */
    @Column(name = "password_hash", nullable = false, length = 255)
    private String passwordHash;

    /** Thời gian tạo tài khoản — tự động gán khi INSERT */
    @CreationTimestamp
    @Column(name = "created_at", nullable = false, updatable = false)
    private LocalDateTime createdAt;

    /**
     * Trạng thái tài khoản:
     *   1 = active (bình thường)
     *   0 = banned (bị cấm)
     */
    @Column(nullable = false)
    private Integer status = 1;

    // ===== Relationship (1 User → 1 PlayerProfile, 1 GameStats) =====

    @OneToOne(mappedBy = "user", cascade = CascadeType.ALL, fetch = FetchType.LAZY)
    private PlayerProfile profile;

    @OneToOne(mappedBy = "user", cascade = CascadeType.ALL, fetch = FetchType.LAZY)
    private GameStats gameStats;

    // Constructor tiện lợi
    public User(String username, String email, String passwordHash) {
        this.username = username;
        this.email = email;
        this.passwordHash = passwordHash;
    }
}
