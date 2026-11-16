package com.saiyan.service;

import com.saiyan.dto.GameStatsDto;
import com.saiyan.entity.GameStats;
import com.saiyan.entity.User;
import com.saiyan.repository.GameStatsRepository;
import com.saiyan.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.HashMap;
import java.util.Map;

/**
 * Service xử lý thống kê và sự kiện gameplay.
 *
 * Bảo mật quan trọng:
 * - Server tự tăng win_count — client không được gửi số này
 * - Server validate thời gian chiến thắng (>= 30 giây)
 * - Username lấy từ JWT đã xác thực, không từ body request
 */
@Service
@RequiredArgsConstructor
public class GameService {

    private final UserRepository userRepository;
    private final GameStatsRepository gameStatsRepository;

    /**
     * Lấy thống kê game của người chơi hiện đang đăng nhập.
     */
    public GameStatsDto getMyStats(String username) {
        User user = findUser(username);
        GameStats stats = getOrCreateStats(user);
        return GameStatsDto.from(stats);
    }

    /**
     * Ghi nhận bắt đầu ván chơi mới: tăng play_count và cập nhật last_played_at.
     *
     * @param username username từ JWT (đáng tin cậy)
     * @return Map chứa thông tin cập nhật
     */
    @Transactional
    public Map<String, Object> startSession(String username) {
        User user = findUser(username);
        GameStats stats = getOrCreateStats(user);

        stats.startNewSession();
        gameStatsRepository.save(stats);

        Map<String, Object> result = new HashMap<>();
        result.put("message", "Ván chơi đã bắt đầu.");
        result.put("playCount", stats.getPlayCount());
        return result;
    }

    /**
     * Ghi nhận chiến thắng (đánh bại Boss).
     *
     * Quy trình:
     * 1. Server tự tăng win_count (+1)
     * 2. So sánh thời gian với kỷ lục hiện tại
     * 3. Cập nhật fastest_win_seconds nếu nhanh hơn
     * 4. Trả về kết quả kèm isNewRecord
     *
     * @param username username từ JWT
     * @param sessionDurationSeconds thời gian ván chơi (đã validate >= 30s bởi DTO)
     */
    @Transactional
    public Map<String, Object> recordWin(String username, int sessionDurationSeconds) {
        // Validate thêm phía service (defence in depth)
        if (sessionDurationSeconds < 30) {
            throw new IllegalArgumentException("Thời gian chiến thắng không hợp lệ.");
        }

        // Giới hạn trên hợp lý: 2 giờ (7200 giây) — tránh dữ liệu bất thường
        if (sessionDurationSeconds > 7200) {
            sessionDurationSeconds = 7200;
        }

        User user = findUser(username);
        GameStats stats = getOrCreateStats(user);

        boolean isNewRecord = stats.recordWin(sessionDurationSeconds);
        gameStatsRepository.save(stats);

        Map<String, Object> result = new HashMap<>();
        result.put("message", "Chiến thắng đã được ghi nhận!");
        result.put("winCount", stats.getWinCount());
        result.put("isNewRecord", isNewRecord);
        result.put("fastestWinSeconds", stats.getFastestWinSeconds());

        // Định dạng kỷ lục dạng mm:ss
        if (stats.getFastestWinSeconds() != null) {
            int mins = stats.getFastestWinSeconds() / 60;
            int secs = stats.getFastestWinSeconds() % 60;
            result.put("fastestWinFormatted", String.format("%d:%02d", mins, secs));
        }

        return result;
    }

    // ===== Private Helpers =====

    private User findUser(String username) {
        return userRepository.findByUsername(username)
            .orElseThrow(() -> new UsernameNotFoundException(
                "Không tìm thấy người dùng: " + username
            ));
    }

    /**
     * Lấy GameStats của user, nếu chưa có thì tạo mới.
     * Đảm bảo người chơi luôn có bảng thống kê dù đăng ký từ phiên bản cũ.
     */
    private GameStats getOrCreateStats(User user) {
        return gameStatsRepository.findByUser(user)
            .orElseGet(() -> {
                GameStats newStats = new GameStats(user);
                return gameStatsRepository.save(newStats);
            });
    }
}
