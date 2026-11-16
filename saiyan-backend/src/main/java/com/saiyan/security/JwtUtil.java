package com.saiyan.security;

import io.jsonwebtoken.*;
import io.jsonwebtoken.io.Decoders;
import io.jsonwebtoken.security.Keys;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.crypto.SecretKey;
import java.util.Date;

/**
 * Tiện ích tạo và xác thực JWT Token.
 *
 * - Tạo token khi đăng nhập thành công.
 * - Xác thực token mỗi khi nhận request từ Unity.
 * - JWT secret chỉ nằm ở server, KHÔNG bao giờ gửi về cho client.
 */
@Component
public class JwtUtil {

    /** Đọc secret key từ application.properties (không hardcode) */
    @Value("${jwt.secret}")
    private String jwtSecret;

    /** Đọc thời gian hết hạn từ application.properties (ms) */
    @Value("${jwt.expiration}")
    private long jwtExpiration;

    /**
     * Tạo SecretKey từ chuỗi secret đã cấu hình.
     * Dùng HMAC-SHA256 (HS256).
     */
    private SecretKey getSigningKey() {
        byte[] keyBytes = Decoders.BASE64.decode(
            java.util.Base64.getEncoder().encodeToString(jwtSecret.getBytes())
        );
        return Keys.hmacShaKeyFor(keyBytes);
    }

    /**
     * Tạo JWT token với username làm subject.
     *
     * @param username tên đăng nhập của người chơi
     * @return chuỗi JWT token
     */
    public String generateToken(String username) {
        return Jwts.builder()
                .subject(username)
                .issuedAt(new Date())
                .expiration(new Date(System.currentTimeMillis() + jwtExpiration))
                .signWith(getSigningKey())
                .compact();
    }

    /**
     * Lấy username từ JWT token.
     *
     * @param token JWT token
     * @return username hoặc ném ngoại lệ nếu token không hợp lệ
     */
    public String extractUsername(String token) {
        return parseClaims(token).getSubject();
    }

    /**
     * Kiểm tra token có hợp lệ không (chữ ký đúng và chưa hết hạn).
     *
     * @param token JWT token cần kiểm tra
     * @return true nếu hợp lệ
     */
    public boolean validateToken(String token) {
        try {
            parseClaims(token);
            return true;
        } catch (JwtException | IllegalArgumentException e) {
            return false;
        }
    }

    /**
     * Parse claims từ JWT token (private method).
     */
    private Claims parseClaims(String token) {
        return Jwts.parser()
                .verifyWith(getSigningKey())
                .build()
                .parseSignedClaims(token)
                .getPayload();
    }
}
