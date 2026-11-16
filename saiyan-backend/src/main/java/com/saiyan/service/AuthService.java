package com.saiyan.service;

import com.saiyan.dto.AuthResponse;
import com.saiyan.dto.LoginRequest;
import com.saiyan.dto.RegisterRequest;
import com.saiyan.entity.GameStats;
import com.saiyan.entity.PlayerProfile;
import com.saiyan.entity.User;
import com.saiyan.repository.GameStatsRepository;
import com.saiyan.repository.PlayerProfileRepository;
import com.saiyan.repository.UserRepository;
import com.saiyan.security.JwtUtil;
import lombok.RequiredArgsConstructor;
import org.springframework.security.authentication.AuthenticationManager;
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

/**
 * Service xử lý đăng ký và đăng nhập.
 *
 * KHÔNG để logic này trong Controller — Controller chỉ nhận request và trả response.
 */
@Service
@RequiredArgsConstructor
public class AuthService {

    private final UserRepository userRepository;
    private final PlayerProfileRepository profileRepository;
    private final GameStatsRepository gameStatsRepository;
    private final PasswordEncoder passwordEncoder;
    private final JwtUtil jwtUtil;
    private final AuthenticationManager authenticationManager;

    /**
     * Đăng ký tài khoản mới.
     *
     * Quy trình:
     * 1. Kiểm tra username và email chưa tồn tại
     * 2. Băm mật khẩu bằng BCrypt
     * 3. Lưu User → PlayerProfile → GameStats (khởi tạo 0)
     * 4. Trả về thông báo thành công
     *
     * @throws IllegalArgumentException nếu username hoặc email đã tồn tại
     */
    @Transactional
    public String register(RegisterRequest request) {
        // Kiểm tra username
        if (userRepository.existsByUsername(request.getUsername())) {
            throw new IllegalArgumentException("Tên người dùng '" + request.getUsername() + "' đã được sử dụng.");
        }

        // Kiểm tra email
        if (userRepository.existsByEmail(request.getEmail())) {
            throw new IllegalArgumentException("Email '" + request.getEmail() + "' đã được đăng ký.");
        }

        // Băm mật khẩu — KHÔNG lưu plaintext
        String hashedPassword = passwordEncoder.encode(request.getPassword());

        // Tạo User
        User user = new User(request.getUsername(), request.getEmail(), hashedPassword);
        userRepository.save(user);

        // Tạo PlayerProfile với tên nhân vật
        PlayerProfile profile = new PlayerProfile(user, request.getCharacterName());
        profileRepository.save(profile);

        // Tạo GameStats rỗng cho người chơi mới
        GameStats stats = new GameStats(user);
        gameStatsRepository.save(stats);

        return "Đăng ký thành công!";
    }

    /**
     * Đăng nhập và trả về JWT token.
     *
     * Quy trình:
     * 1. Dùng AuthenticationManager để kiểm tra username/password
     * 2. Nếu sai → ném ngoại lệ (Spring Security tự xử lý)
     * 3. Tạo JWT token
     * 4. Trả về AuthResponse với token và thông tin cơ bản
     *
     * @throws org.springframework.security.core.AuthenticationException nếu sai thông tin
     */
    public AuthResponse login(LoginRequest request) {
        // Spring Security tự xác thực username và password với BCrypt
        authenticationManager.authenticate(
            new UsernamePasswordAuthenticationToken(
                request.getUsername(),
                request.getPassword()
            )
        );

        // Nếu đến đây = xác thực thành công
        User user = userRepository.findByUsername(request.getUsername())
            .orElseThrow(); // Đã xác thực nên chắc chắn tồn tại

        // Lấy tên nhân vật
        String characterName = profileRepository.findByUser(user)
            .map(PlayerProfile::getCharacterName)
            .orElse("Warrior");

        // Tạo token
        String token = jwtUtil.generateToken(user.getUsername());

        return new AuthResponse(token, 86400000L, user.getUsername(), characterName);
    }
}
