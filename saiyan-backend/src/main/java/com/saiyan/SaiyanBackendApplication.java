package com.saiyan;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;

/**
 * Điểm khởi động chính của Saiyan Backend.
 * Chạy lệnh: mvn spring-boot:run
 */
@SpringBootApplication
public class SaiyanBackendApplication {

    public static void main(String[] args) {
        SpringApplication.run(SaiyanBackendApplication.class, args);
    }
}
