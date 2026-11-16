package com.saiyan.entity;

import jakarta.persistence.*;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;
import org.hibernate.annotations.CreationTimestamp;

import java.time.LocalDateTime;

/**
 * Entity ánh xạ với bảng `player_profiles`.
 * Lưu tên nhân vật hiển thị trong game.
 * Quan hệ 1-1 với User.
 */
@Entity
@Table(name = "player_profiles")
@Getter @Setter @NoArgsConstructor
public class PlayerProfile {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    /** Khóa ngoại liên kết với bảng users */
    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "user_id", nullable = false, unique = true)
    private User user;

    /**
     * Tên nhân vật hiển thị trong game.
     * Mặc định là "Warrior" nếu không nhập khi đăng ký.
     */
    @Column(name = "character_name", nullable = false, length = 50)
    private String characterName = "Warrior";

    /** Thời điểm tạo hồ sơ */
    @CreationTimestamp
    @Column(name = "created_at", nullable = false, updatable = false)
    private LocalDateTime createdAt;

    // Constructor tiện lợi
    public PlayerProfile(User user, String characterName) {
        this.user = user;
        this.characterName = (characterName != null && !characterName.isBlank())
                ? characterName : "Warrior";
    }
}
