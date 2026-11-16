package com.saiyan.controller;

import com.saiyan.dto.GameStatsDto;
import com.saiyan.dto.RecordWinRequest;
import com.saiyan.service.GameService;
import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.web.bind.annotation.*;

import java.util.Map;

/**
 * Controller xử lý các sự kiện gameplay và thống kê.
 * Tất cả endpoint YÊU CẦU JWT.
 */
@RestController
@RequestMapping("/api/game")
@RequiredArgsConstructor
public class GameController {

    private final GameService gameService;

    /**
     * GET /api/game/stats — Lấy thống kê game của người chơi hiện tại
     *
     * Header: Authorization: Bearer <token>
     * Response 200: { "playCount", "winCount", "fastestWinSeconds", "fastestWinFormatted", "lastPlayedAt" }
     */
    @GetMapping("/stats")
    public ResponseEntity<GameStatsDto> getMyStats(
            @AuthenticationPrincipal UserDetails userDetails) {

        GameStatsDto stats = gameService.getMyStats(userDetails.getUsername());
        return ResponseEntity.ok(stats);
    }

    /**
     * POST /api/game/start-session — Ghi nhận bắt đầu ván chơi mới
     *
     * Gọi khi người chơi nhấn Play và bắt đầu vào MainScene.
     * Tăng play_count và cập nhật last_played_at.
     *
     * Header: Authorization: Bearer <token>
     * Request body: (trống)
     * Response 200: { "message": "...", "playCount": 5 }
     */
    @PostMapping("/start-session")
    public ResponseEntity<Map<String, Object>> startSession(
            @AuthenticationPrincipal UserDetails userDetails) {

        Map<String, Object> result = gameService.startSession(userDetails.getUsername());
        return ResponseEntity.ok(result);
    }

    /**
     * POST /api/game/record-win — Ghi nhận chiến thắng sau khi đánh bại Boss
     *
     * Server tự tăng win_count — Unity KHÔNG được gửi số chiến thắng.
     * Unity chỉ gửi thời gian hoàn thành ván (sessionDurationSeconds).
     *
     * Header: Authorization: Bearer <token>
     * Request body: { "sessionDurationSeconds": 185 }
     * Response 200: { "message", "winCount", "isNewRecord", "fastestWinSeconds", "fastestWinFormatted" }
     */
    @PostMapping("/record-win")
    public ResponseEntity<?> recordWin(
            @AuthenticationPrincipal UserDetails userDetails,
            @Valid @RequestBody RecordWinRequest request) {

        try {
            Map<String, Object> result = gameService.recordWin(
                userDetails.getUsername(),
                request.getSessionDurationSeconds()
            );
            return ResponseEntity.ok(result);
        } catch (IllegalArgumentException e) {
            return ResponseEntity.badRequest().body(Map.of(
                "error", "INVALID_SESSION_DATA",
                "message", e.getMessage()
            ));
        }
    }
}
