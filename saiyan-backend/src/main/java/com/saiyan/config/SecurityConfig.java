package com.saiyan.config;

import com.saiyan.security.JwtAuthFilter;
import lombok.RequiredArgsConstructor;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.authentication.AuthenticationManager;
import org.springframework.security.authentication.AuthenticationProvider;
import org.springframework.security.authentication.dao.DaoAuthenticationProvider;
import org.springframework.security.config.annotation.authentication.configuration.AuthenticationConfiguration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity;
import org.springframework.security.config.annotation.web.configurers.AbstractHttpConfigurer;
import org.springframework.security.config.http.SessionCreationPolicy;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.security.web.SecurityFilterChain;
import org.springframework.security.web.authentication.UsernamePasswordAuthenticationFilter;
import org.springframework.web.cors.CorsConfiguration;
import org.springframework.web.cors.CorsConfigurationSource;
import org.springframework.web.cors.UrlBasedCorsConfigurationSource;

import java.util.List;

/**
 * Cấu hình bảo mật Spring Security.
 *
 * Giải quyết Circular Dependency:
 *   - JwtAuthFilter inject UserDetailsService (từ UserDetailsServiceImpl @Service)
 *   - SecurityConfig inject JwtAuthFilter và UserDetailsService
 *   - UserDetailsService được tạo bởi UserDetailsServiceImpl, KHÔNG phải @Bean ở đây
 *   → Không còn vòng tròn phụ thuộc!
 */
@Configuration
@EnableWebSecurity
@RequiredArgsConstructor
public class SecurityConfig {

    private final JwtAuthFilter jwtAuthFilter;

    // Inject UserDetailsServiceImpl (đã là @Service) — không tạo @Bean ở đây nữa
    private final UserDetailsService userDetailsService;

    /**
     * Chuỗi filter bảo mật — định nghĩa quy tắc truy cập cho từng endpoint.
     */
    @Bean
    public SecurityFilterChain securityFilterChain(HttpSecurity http) throws Exception {
        http
            // Tắt CSRF (REST API không dùng cookie session)
            .csrf(AbstractHttpConfigurer::disable)

            // Cấu hình CORS (cho phép Unity kết nối từ mọi IP khi dev)
            .cors(cors -> cors.configurationSource(corsConfigurationSource()))

            // Quy tắc phân quyền endpoint
            .authorizeHttpRequests(auth -> auth
                // Công khai: Đăng ký và Đăng nhập
                .requestMatchers("/api/auth/**").permitAll()
                // Mọi endpoint khác cần JWT
                .anyRequest().authenticated()
            )

            // Dùng Stateless (không lưu session phía server)
            .sessionManagement(sess -> sess
                .sessionCreationPolicy(SessionCreationPolicy.STATELESS)
            )

            // Thêm JwtAuthFilter trước filter xác thực mặc định của Spring
            .authenticationProvider(authenticationProvider())
            .addFilterBefore(jwtAuthFilter, UsernamePasswordAuthenticationFilter.class);

        return http.build();
    }

    /**
     * CORS Configuration — cho phép Unity (mọi origin) kết nối khi phát triển.
     * Trong production, nên giới hạn chỉ domain/IP của game.
     */
    @Bean
    public CorsConfigurationSource corsConfigurationSource() {
        CorsConfiguration config = new CorsConfiguration();
        config.setAllowedOriginPatterns(List.of("*")); // Dev: cho phép mọi IP
        config.setAllowedMethods(List.of("GET", "POST", "PUT", "DELETE", "OPTIONS"));
        config.setAllowedHeaders(List.of("*"));
        config.setAllowCredentials(false);

        UrlBasedCorsConfigurationSource source = new UrlBasedCorsConfigurationSource();
        source.registerCorsConfiguration("/**", config);
        return source;
    }

    /**
     * AuthenticationProvider dùng BCrypt để xác thực username/password.
     * Dùng UserDetailsService từ UserDetailsServiceImpl.
     */
    @Bean
    public AuthenticationProvider authenticationProvider() {
        DaoAuthenticationProvider provider = new DaoAuthenticationProvider();
        provider.setUserDetailsService(userDetailsService);
        provider.setPasswordEncoder(passwordEncoder());
        return provider;
    }

    /**
     * BCryptPasswordEncoder — băm mật khẩu trước khi lưu vào DB.
     * BCrypt tự động thêm salt và không bao giờ giải mã được.
     */
    @Bean
    public PasswordEncoder passwordEncoder() {
        return new BCryptPasswordEncoder(12); // Strength 12 = an toàn và nhanh vừa
    }

    /**
     * AuthenticationManager — cần thiết để AuthService gọi authenticate().
     */
    @Bean
    public AuthenticationManager authenticationManager(
            AuthenticationConfiguration config) throws Exception {
        return config.getAuthenticationManager();
    }
}
