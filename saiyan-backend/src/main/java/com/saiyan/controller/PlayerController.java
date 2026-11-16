package com.saiyan.controller;

import com.saiyan.dto.PlayerProfileDto;
import com.saiyan.service.PlayerService;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.web.bind.annotation.*;

/**
 * Controller lấy thông tin hồ sơ người chơi.
 * Tất cả endpoint này YÊU CẦU JWT (đã cấu hình trong SecurityConfig).
 *
 * Quan trọng: Username lấy từ @AuthenticationPrincipal (JWT đã xác thực),
 * KHÔNG từ request body hay path variable do client gửi lên.
 */
@RestController
@RequestMapping("/api/player")
@RequiredArgsConstructor
public class PlayerController {

    private final PlayerService playerService;

    /**
     * GET /api/player/me — Lấy hồ sơ người chơi đang đăng nhập
     *
     * Header: Authorization: Bearer <token>
     * Response 200: { "userId", "username", "email", "characterName", "createdAt" }
     */
    @GetMapping("/me")
    public ResponseEntity<PlayerProfileDto> getMyProfile(
            @AuthenticationPrincipal UserDetails userDetails) {

        PlayerProfileDto profile = playerService.getMyProfile(userDetails.getUsername());
        return ResponseEntity.ok(profile);
    }
}
