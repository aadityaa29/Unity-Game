import pygame
import math
import random
import sys

# Initialize Pygame
pygame.init()

# Constants
SCREEN_WIDTH = 1024
SCREEN_HEIGHT = 768
FPS = 60
GRAVITY = 0.8
JUMP_STRENGTH = -15
PLAYER_SPEED = 5

# Colors
WHITE = (255, 255, 255)
BLACK = (0, 0, 0)
BLUE = (0, 100, 255)
RED = (255, 0, 0)
GREEN = (0, 255, 0)
YELLOW = (255, 255, 0)
BROWN = (139, 69, 19)
PURPLE = (128, 0, 128)

class Player:
    def __init__(self, x, y):
        self.x = x
        self.y = y
        self.width = 30
        self.height = 50
        self.vel_x = 0
        self.vel_y = 0
        self.on_ground = False
        self.rect = pygame.Rect(x, y, self.width, self.height)
    
    def update(self, platforms):
        # Handle input
        keys = pygame.key.get_pressed()
        self.vel_x = 0
        
        if keys[pygame.K_a] or keys[pygame.K_LEFT]:
            self.vel_x = -PLAYER_SPEED
        if keys[pygame.K_d] or keys[pygame.K_RIGHT]:
            self.vel_x = PLAYER_SPEED
        if (keys[pygame.K_w] or keys[pygame.K_SPACE] or keys[pygame.K_UP]) and self.on_ground:
            self.vel_y = JUMP_STRENGTH
            self.on_ground = False
        
        # Apply gravity
        self.vel_y += GRAVITY
        
        # Move horizontally
        self.x += self.vel_x
        self.rect.x = self.x
        
        # Check horizontal collisions
        for platform in platforms:
            if self.rect.colliderect(platform.rect):
                if self.vel_x > 0:  # Moving right
                    self.rect.right = platform.rect.left
                elif self.vel_x < 0:  # Moving left
                    self.rect.left = platform.rect.right
                self.x = self.rect.x
        
        # Move vertically
        self.y += self.vel_y
        self.rect.y = self.y
        
        # Check vertical collisions
        self.on_ground = False
        for platform in platforms:
            if self.rect.colliderect(platform.rect):
                if self.vel_y > 0:  # Falling
                    self.rect.bottom = platform.rect.top
                    self.on_ground = True
                    self.vel_y = 0
                elif self.vel_y < 0:  # Jumping
                    self.rect.top = platform.rect.bottom
                    self.vel_y = 0
                self.y = self.rect.y
        
        # Keep player on screen
        if self.x < 0:
            self.x = 0
            self.rect.x = self.x
        elif self.x > SCREEN_WIDTH - self.width:
            self.x = SCREEN_WIDTH - self.width
            self.rect.x = self.x
        
        # Reset if player falls off screen
        if self.y > SCREEN_HEIGHT:
            self.x = 100
            self.y = 100
            self.vel_y = 0
            self.rect.x = self.x
            self.rect.y = self.y
    
    def draw(self, screen):
        pygame.draw.rect(screen, BLUE, self.rect)
        # Draw simple face
        pygame.draw.circle(screen, WHITE, (self.rect.centerx - 5, self.rect.centery - 10), 3)
        pygame.draw.circle(screen, WHITE, (self.rect.centerx + 5, self.rect.centery - 10), 3)

class Platform:
    def __init__(self, x, y, width, height, moving=False, move_range=100):
        self.x = x
        self.y = y
        self.width = width
        self.height = height
        self.rect = pygame.Rect(x, y, width, height)
        self.moving = moving
        self.move_range = move_range
        self.move_speed = 2
        self.move_direction = 1
        self.start_x = x
    
    def update(self):
        if self.moving:
            self.x += self.move_speed * self.move_direction
            
            if self.x <= self.start_x or self.x >= self.start_x + self.move_range:
                self.move_direction *= -1
            
            self.rect.x = self.x
    
    def draw(self, screen):
        color = PURPLE if self.moving else BROWN
        pygame.draw.rect(screen, color, self.rect)
        pygame.draw.rect(screen, BLACK, self.rect, 2)

class Collectible:
    def __init__(self, x, y):
        self.x = x
        self.y = y
        self.radius = 15
        self.collected = False
        self.bob_offset = 0
        self.rotation = 0
        self.rect = pygame.Rect(x - self.radius, y - self.radius, self.radius * 2, self.radius * 2)
    
    def update(self):
        if not self.collected:
            self.bob_offset = math.sin(pygame.time.get_ticks() / 200) * 5
            self.rotation += 5
            self.rect.centery = self.y + self.bob_offset
    
    def draw(self, screen):
        if not self.collected:
            # Draw coin with rotation effect
            color = YELLOW if (self.rotation // 10) % 2 == 0 else (255, 215, 0)
            pygame.draw.circle(screen, color, (int(self.rect.centerx), int(self.rect.centery)), self.radius)
            pygame.draw.circle(screen, BLACK, (int(self.rect.centerx), int(self.rect.centery)), self.radius, 2)
            # Draw coin details
            pygame.draw.circle(screen, BLACK, (int(self.rect.centerx), int(self.rect.centery)), self.radius - 5, 2)

class Game:
    def __init__(self):
        self.screen = pygame.display.set_mode((SCREEN_WIDTH, SCREEN_HEIGHT))
        pygame.display.set_caption("Simple Unity Platformer - Python Version")
        self.clock = pygame.time.Clock()
        self.font = pygame.font.Font(None, 36)
        self.small_font = pygame.font.Font(None, 24)
        
        # Game state
        self.score = 0
        self.total_collectibles = 10
        self.game_time = 180  # 3 minutes in seconds
        self.start_time = pygame.time.get_ticks()
        self.game_over = False
        self.game_won = False
        self.paused = False
        
        # Create game objects
        self.player = Player(100, 100)
        self.platforms = self.create_platforms()
        self.collectibles = self.create_collectibles()
    
    def create_platforms(self):
        platforms = []
        
        # Ground platforms
        platforms.append(Platform(0, SCREEN_HEIGHT - 40, SCREEN_WIDTH, 40))
        
        # Static platforms
        platforms.append(Platform(200, SCREEN_HEIGHT - 200, 150, 20))
        platforms.append(Platform(500, SCREEN_HEIGHT - 300, 150, 20))
        platforms.append(Platform(100, SCREEN_HEIGHT - 400, 100, 20))
        platforms.append(Platform(700, SCREEN_HEIGHT - 250, 120, 20))
        platforms.append(Platform(300, SCREEN_HEIGHT - 500, 100, 20))
        
        # Moving platforms
        platforms.append(Platform(400, SCREEN_HEIGHT - 150, 100, 20, moving=True, move_range=200))
        platforms.append(Platform(600, SCREEN_HEIGHT - 400, 80, 20, moving=True, move_range=150))
        platforms.append(Platform(50, SCREEN_HEIGHT - 300, 80, 20, moving=True, move_range=100))
        
        return platforms
    
    def create_collectibles(self):
        collectibles = []
        positions = [
            (250, SCREEN_HEIGHT - 240),
            (550, SCREEN_HEIGHT - 340),
            (150, SCREEN_HEIGHT - 440),
            (750, SCREEN_HEIGHT - 290),
            (350, SCREEN_HEIGHT - 540),
            (450, SCREEN_HEIGHT - 190),
            (650, SCREEN_HEIGHT - 440),
            (100, SCREEN_HEIGHT - 340),
            (800, SCREEN_HEIGHT - 200),
            (500, SCREEN_HEIGHT - 600)
        ]
        
        for x, y in positions:
            collectibles.append(Collectible(x, y))
        
        return collectibles
    
    def update(self):
        if self.paused or self.game_over:
            return
        
        # Update game timer
        current_time = pygame.time.get_ticks()
        elapsed_time = (current_time - self.start_time) / 1000
        remaining_time = max(0, self.game_time - elapsed_time)
        
        if remaining_time <= 0 and not self.game_won:
            self.game_over = True
            return
        
        # Update game objects
        self.player.update(self.platforms)
        
        for platform in self.platforms:
            platform.update()
        
        for collectible in self.collectibles:
            collectible.update()
        
        # Check collectible collisions
        for collectible in self.collectibles:
            if not collectible.collected and self.player.rect.colliderect(collectible.rect):
                collectible.collected = True
                self.score += 1
                
                if self.score >= self.total_collectibles:
                    self.game_won = True
                    self.game_over = True
    
    def draw(self):
        self.screen.fill(WHITE)
        
        # Draw game objects
        for platform in self.platforms:
            platform.draw(self.screen)
        
        for collectible in self.collectibles:
            collectible.draw(self.screen)
        
        self.player.draw(self.screen)
        
        # Draw UI
        score_text = self.font.render(f"Score: {self.score}/{self.total_collectibles}", True, BLACK)
        self.screen.blit(score_text, (10, 10))
        
        # Draw timer
        current_time = pygame.time.get_ticks()
        elapsed_time = (current_time - self.start_time) / 1000
        remaining_time = max(0, self.game_time - elapsed_time)
        minutes = int(remaining_time // 60)
        seconds = int(remaining_time % 60)
        timer_text = self.font.render(f"Time: {minutes:02d}:{seconds:02d}", True, BLACK)
        self.screen.blit(timer_text, (SCREEN_WIDTH - 200, 10))
        
        # Draw instructions
        instructions = [
            "Controls:",
            "A/D or Arrow Keys - Move",
            "W/Space/Up Arrow - Jump",
            "P - Pause",
            "R - Restart",
            "ESC - Quit"
        ]
        for i, instruction in enumerate(instructions):
            text = self.small_font.render(instruction, True, BLACK)
            self.screen.blit(text, (10, SCREEN_HEIGHT - 150 + i * 25))
        
        # Draw game over screen
        if self.game_over:
            overlay = pygame.Surface((SCREEN_WIDTH, SCREEN_HEIGHT))
            overlay.set_alpha(128)
            overlay.fill(BLACK)
            self.screen.blit(overlay, (0, 0))
            
            if self.game_won:
                game_over_text = self.font.render("Congratulations! You collected all items!", True, WHITE)
            else:
                game_over_text = self.font.render("Time's up! Game Over!", True, WHITE)
            
            final_score_text = self.font.render(f"Final Score: {self.score}/{self.total_collectibles}", True, WHITE)
            restart_text = self.font.render("Press R to restart or ESC to quit", True, WHITE)
            
            # Center the text
            game_over_rect = game_over_text.get_rect(center=(SCREEN_WIDTH//2, SCREEN_HEIGHT//2 - 50))
            final_score_rect = final_score_text.get_rect(center=(SCREEN_WIDTH//2, SCREEN_HEIGHT//2))
            restart_rect = restart_text.get_rect(center=(SCREEN_WIDTH//2, SCREEN_HEIGHT//2 + 50))
            
            self.screen.blit(game_over_text, game_over_rect)
            self.screen.blit(final_score_text, final_score_rect)
            self.screen.blit(restart_text, restart_rect)
        
        # Draw pause screen
        if self.paused:
            overlay = pygame.Surface((SCREEN_WIDTH, SCREEN_HEIGHT))
            overlay.set_alpha(128)
            overlay.fill(BLACK)
            self.screen.blit(overlay, (0, 0))
            
            pause_text = self.font.render("PAUSED", True, WHITE)
            resume_text = self.font.render("Press P to resume", True, WHITE)
            
            pause_rect = pause_text.get_rect(center=(SCREEN_WIDTH//2, SCREEN_HEIGHT//2))
            resume_rect = resume_text.get_rect(center=(SCREEN_WIDTH//2, SCREEN_HEIGHT//2 + 50))
            
            self.screen.blit(pause_text, pause_rect)
            self.screen.blit(resume_text, resume_rect)
        
        pygame.display.flip()
    
    def handle_events(self):
        for event in pygame.event.get():
            if event.type == pygame.QUIT:
                return False
            elif event.type == pygame.KEYDOWN:
                if event.key == pygame.K_ESCAPE:
                    return False
                elif event.key == pygame.K_p:
                    self.paused = not self.paused
                elif event.key == pygame.K_r:
                    self.restart()
        
        return True
    
    def restart(self):
        self.score = 0
        self.start_time = pygame.time.get_ticks()
        self.game_over = False
        self.game_won = False
        self.paused = False
        self.player = Player(100, 100)
        self.collectibles = self.create_collectibles()
    
    def run(self):
        running = True
        while running:
            running = self.handle_events()
            self.update()
            self.draw()
            self.clock.tick(FPS)
        
        pygame.quit()

if __name__ == "__main__":
    try:
        game = Game()
        game.run()
    except Exception as e:
        print(f"Error running game: {e}")
        print("Make sure you have pygame installed: pip install pygame")
        sys.exit(1)
