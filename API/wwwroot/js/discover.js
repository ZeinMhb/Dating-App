// Discover page swipe functionality
class SwipeCards {
    constructor() {
        this.currentCard = 0;
        this.cards = document.querySelectorAll('.dating-card');
        this.likeBtn = document.getElementById('likeBtn');
        this.passBtn = document.getElementById('passBtn');
        this.matchModal = new bootstrap.Modal(document.getElementById('matchModal'));
        
        this.init();
    }

    init() {
        if (this.cards.length === 0) return;

        // Add event listeners
        if (this.likeBtn) {
            this.likeBtn.addEventListener('click', () => this.like());
        }
        if (this.passBtn) {
            this.passBtn.addEventListener('click', () => this.pass());
        }

        // Add touch/mouse events for swiping
        this.cards.forEach((card, index) => {
            this.addSwipeEvents(card, index);
        });

        // Keyboard shortcuts
        document.addEventListener('keydown', (e) => {
            if (e.key === 'ArrowLeft') this.pass();
            if (e.key === 'ArrowRight') this.like();
        });

        this.showCurrentCard();
    }

    addSwipeEvents(card, index) {
        let startX = 0;
        let currentX = 0;
        let isDragging = false;

        // Mouse events
        card.addEventListener('mousedown', (e) => {
            if (index !== this.currentCard) return;
            startX = e.clientX;
            isDragging = true;
            card.style.cursor = 'grabbing';
        });

        document.addEventListener('mousemove', (e) => {
            if (!isDragging || index !== this.currentCard) return;
            currentX = e.clientX - startX;
            this.updateCardPosition(card, currentX);
        });

        document.addEventListener('mouseup', () => {
            if (!isDragging || index !== this.currentCard) return;
            isDragging = false;
            card.style.cursor = 'pointer';
            this.handleSwipeEnd(card, currentX);
        });

        // Touch events
        card.addEventListener('touchstart', (e) => {
            if (index !== this.currentCard) return;
            startX = e.touches[0].clientX;
            isDragging = true;
        });

        card.addEventListener('touchmove', (e) => {
            if (!isDragging || index !== this.currentCard) return;
            e.preventDefault();
            currentX = e.touches[0].clientX - startX;
            this.updateCardPosition(card, currentX);
        });

        card.addEventListener('touchend', () => {
            if (!isDragging || index !== this.currentCard) return;
            isDragging = false;
            this.handleSwipeEnd(card, currentX);
        });
    }

    updateCardPosition(card, deltaX) {
        const rotation = deltaX / 10;
        card.style.transform = `translateX(${deltaX}px) rotate(${rotation}deg)`;
        card.style.opacity = 1 - Math.abs(deltaX) / 300;

        // Add visual feedback
        if (deltaX > 50) {
            card.classList.add('swipe-hint-right');
            card.classList.remove('swipe-hint-left');
        } else if (deltaX < -50) {
            card.classList.add('swipe-hint-left');
            card.classList.remove('swipe-hint-right');
        } else {
            card.classList.remove('swipe-hint-left', 'swipe-hint-right');
        }
    }

    handleSwipeEnd(card, deltaX) {
        const threshold = 100;
        
        if (Math.abs(deltaX) > threshold) {
            if (deltaX > 0) {
                this.like();
            } else {
                this.pass();
            }
        } else {
            // Snap back to center
            card.style.transform = '';
            card.style.opacity = '';
            card.classList.remove('swipe-hint-left', 'swipe-hint-right');
        }
    }

    like() {
        if (this.currentCard >= this.cards.length) return;
        
        const card = this.cards[this.currentCard];
        const userId = card.dataset.userId;
        
        this.animateCard(card, 'right');
        this.sendLike(userId);
    }

    pass() {
        if (this.currentCard >= this.cards.length) return;
        
        const card = this.cards[this.currentCard];
        const userId = card.dataset.userId;
        
        this.animateCard(card, 'left');
        this.sendDislike(userId);
    }

    animateCard(card, direction) {
        card.classList.add(`swipe-${direction}`);
        
        setTimeout(() => {
            card.style.display = 'none';
            this.nextCard();
        }, 300);
    }

    nextCard() {
        this.currentCard++;
        this.showCurrentCard();
    }

    showCurrentCard() {
        if (this.currentCard >= this.cards.length) {
            this.showNoMoreCards();
            return;
        }

        // Ensure current card is visible and on top
        this.cards.forEach((card, index) => {
            if (index < this.currentCard) {
                card.style.display = 'none';
            } else if (index === this.currentCard) {
                card.style.zIndex = 10;
                card.style.transform = '';
            } else {
                card.style.zIndex = 10 - (index - this.currentCard);
            }
        });
    }

    showNoMoreCards() {
        const cardStack = document.getElementById('cardStack');
        cardStack.innerHTML = `
            <div class="text-center mt-5">
                <i class="fas fa-heart-broken fa-4x text-muted mb-3"></i>
                <h4>No more profiles to show</h4>
                <p class="text-muted">Check back later for new matches!</p>
                <a href="/Match" class="btn btn-primary">
                    <i class="fas fa-heart"></i> View Your Matches
                </a>
            </div>
        `;
        
        // Hide action buttons
        if (this.likeBtn) this.likeBtn.style.display = 'none';
        if (this.passBtn) this.passBtn.style.display = 'none';
    }

    async sendLike(userId) {
        try {
            const response = await fetch('/Match/Like', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
                },
                body: JSON.stringify({ targetUserId: userId })
            });
            
            const result = await response.json();
            
            if (result.success && result.isMatch) {
                this.showMatchModal(userId);
            }
        } catch (error) {
            console.error('Error sending like:', error);
        }
    }

    async sendDislike(userId) {
        try {
            await fetch('/Match/Dislike', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
                },
                body: JSON.stringify({ targetUserId: userId })
            });
        } catch (error) {
            console.error('Error sending dislike:', error);
        }
    }

    showMatchModal(userId) {
        // Update modal content
        const userCard = document.querySelector(`[data-user-id="${userId}"]`);
        const userName = userCard?.querySelector('h4')?.textContent?.split(',')[0] || 'Someone';
        
        document.getElementById('matchedUserName').textContent = userName;
        document.getElementById('sendMessageBtn').onclick = () => {
            window.location.href = `/Message/Chat?userId=${userId}`;
        };
        
        this.matchModal.show();
    }
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    new SwipeCards();
});