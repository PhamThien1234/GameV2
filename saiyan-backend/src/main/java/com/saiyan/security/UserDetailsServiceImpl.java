package com.saiyan.security;

import com.saiyan.entity.User;
import com.saiyan.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.stereotype.Service;

/**
 * Triển khai UserDetailsService — nạp thông tin người dùng từ database.
 *
 * Tách thành class riêng để tránh Circular Dependency:
 *   SecurityConfig → JwtAuthFilter → UserDetailsService → SecurityConfig (vòng tròn!)
 *
 * Giải pháp: UserDetailsServiceImpl là @Service độc lập,
 * SecurityConfig và JwtAuthFilter đều inject từ đây.
 */
@Service
@RequiredArgsConstructor
public class UserDetailsServiceImpl implements UserDetailsService {

    private final UserRepository userRepository;

    @Override
    public UserDetails loadUserByUsername(String username) throws UsernameNotFoundException {
        User user = userRepository.findByUsername(username)
            .orElseThrow(() -> new UsernameNotFoundException(
                "Không tìm thấy người dùng: " + username
            ));

        return org.springframework.security.core.userdetails.User
            .withUsername(user.getUsername())
            .password(user.getPasswordHash())
            .authorities("ROLE_PLAYER")
            .accountLocked(user.getStatus() == 0) // Status 0 = bị cấm
            .build();
    }
}
