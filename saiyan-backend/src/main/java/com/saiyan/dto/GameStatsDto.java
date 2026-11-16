package com.saiyan.dto;

import com.saiyan.entity.GameStats;
import lombok.Getter;
import lombok.Setter;

import java.time.LocalDateTime;

/**
 * DTO trả về thống kê game của người chơi.
 */
@Getter @Setter
public class GameStatsDto {

    private int playCount;
    private int winCount;

    /** NULL nếu chưa thắng lần nào */
    private Integer fastestWinSeconds;

    /**
     * Chuỗi hiển thị kỷ lục thời gian dạng "mm:ss".
     * Ví dụ: 185 giây → "3:05"
     */
    private String fastestWinFormatted;

    private LocalDateTime lastPlayedAt;

    /** Tạo DTO từ Entity GameStats */
    public static GameStatsDto from(GameStats stats) {
        GameStatsDto dto = new GameStatsDto();
        dto.playCount = stats.getPlayCount();
        dto.winCount = stats.getWinCount();
        dto.fastestWinSeconds = stats.getFastestWinSeconds();
        dto.lastPlayedAt = stats.getLastPlayedAt();

        // Định dạng thời gian thành "phút:giây"
        if (stats.getFastestWinSeconds() != null) {
            int mins = stats.getFastestWinSeconds() / 60;
            int secs = stats.getFastestWinSeconds() % 60;
            dto.fastestWinFormatted = String.format("%d:%02d", mins, secs);
        } else {
            dto.fastestWinFormatted = "--:--";
        }

        return dto;
    }
}
