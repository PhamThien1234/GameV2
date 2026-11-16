package com.saiyan.service;

import com.saiyan.dto.PlayerProfileDto;
import com.saiyan.entity.PlayerProfile;
import com.saiyan.entity.User;
import com.saiyan.repository.PlayerProfileRepository;
import com.saiyan.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.stereotype.Service;

/**
 * Service xử lý thông tin hồ sơ người chơi.
 */
@Service
@RequiredArgsConstructor
public class PlayerService {

    private final UserRepository userRepository;
    private final PlayerProfileRepository profileRepository;

    /**
     * Lấy hồ sơ người chơi hiện đang đăng nhập.
     * Username lấy từ JWT token (đã xác thực bởi JwtAuthFilter) — không tin client.
     *
     * @param username username lấy từ SecurityContext (đáng tin cậy)
     * @return PlayerProfileDto an toàn để gửi về client
     */
    public PlayerProfileDto getMyProfile(String username) {
        User user = userRepository.findByUsername(username)
            .orElseThrow(() -> new UsernameNotFoundException(
                "Không tìm thấy người dùng: " + username
            ));

        PlayerProfile profile = profileRepository.findByUser(user).orElse(null);
        return PlayerProfileDto.from(user, profile);
    }
}
