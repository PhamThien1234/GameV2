package com.saiyan.repository;

import com.saiyan.entity.PlayerProfile;
import com.saiyan.entity.User;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.stereotype.Repository;

import java.util.Optional;

/**
 * Repository truy cập bảng `player_profiles`.
 */
@Repository
public interface PlayerProfileRepository extends JpaRepository<PlayerProfile, Long> {

    /** Tìm hồ sơ của một User cụ thể */
    Optional<PlayerProfile> findByUser(User user);

    /** Tìm hồ sơ theo userId (tiện hơn khi chỉ có ID) */
    Optional<PlayerProfile> findByUserId(Long userId);
}
