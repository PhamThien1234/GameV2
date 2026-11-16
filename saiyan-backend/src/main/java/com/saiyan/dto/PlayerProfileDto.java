package com.saiyan.dto;

import com.saiyan.entity.PlayerProfile;
import com.saiyan.entity.User;
import lombok.Getter;
import lombok.Setter;

import java.time.LocalDateTime;

/**
 * DTO trả về hồ sơ người chơi.
 * Chỉ chứa thông tin an toàn để hiển thị — KHÔNG có password_hash.
 */
@Getter @Setter
public class PlayerProfileDto {

    private Long userId;
    private String username;
    private String email;
    private String characterName;
    private LocalDateTime createdAt;

    /** Tạo DTO từ Entity User và PlayerProfile */
    public static PlayerProfileDto from(User user, PlayerProfile profile) {
        PlayerProfileDto dto = new PlayerProfileDto();
        dto.userId = user.getId();
        dto.username = user.getUsername();
        dto.email = user.getEmail();
        dto.characterName = profile != null ? profile.getCharacterName() : "Warrior";
        dto.createdAt = user.getCreatedAt();
        return dto;
    }
}
