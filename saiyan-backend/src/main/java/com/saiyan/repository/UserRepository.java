package com.saiyan.repository;

import com.saiyan.entity.User;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.stereotype.Repository;

import java.util.Optional;

/**
 * Repository truy cập bảng `users`.
 * Spring Data JPA tự động tạo các câu SQL từ tên phương thức.
 */
@Repository
public interface UserRepository extends JpaRepository<User, Long> {

    /** Tìm user theo username (dùng khi đăng nhập) */
    Optional<User> findByUsername(String username);

    /** Tìm user theo email */
    Optional<User> findByEmail(String email);

    /** Kiểm tra username đã tồn tại chưa (tránh trùng khi đăng ký) */
    boolean existsByUsername(String username);

    /** Kiểm tra email đã tồn tại chưa */
    boolean existsByEmail(String email);
}
