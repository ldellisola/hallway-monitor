let WIDTH = 128;
let HEIGHT = 32;
let PIXEL_PITCH = 3; // in mm, determines both LED size and spacing
let LED_COLOR = '#ffaa00';

let autoRefreshInterval = null;

// Get current refresh rate from slider
function getRefreshRate() {
    return parseInt(document.getElementById('refreshRate').value, 10);
}

// Update refresh rate display and restart interval if running
function onRefreshRateChange() {
    const rate = getRefreshRate();
    document.getElementById('refreshRateValue').textContent = `${rate}ms`;
    
    // Restart interval with new rate if auto-refresh is active
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
        autoRefreshInterval = setInterval(fetchDisplay, rate);
    }
}

// Initialize the LED matrix grid
function initMatrix() {
    const matrix = document.getElementById('matrix');
    matrix.innerHTML = '';
    
    // Scale factor: 1mm pitch = ~4 screen pixels for reasonable display size
    const scaleFactor = 4;
    const pitchPx = PIXEL_PITCH * scaleFactor;
    
    // LED size is typically 60-70% of pitch, gap is the remainder
    const ledSize = Math.max(1, Math.round(pitchPx * 0.65));
    const gap = Math.max(1, pitchPx - ledSize);
    
    matrix.style.gridTemplateColumns = `repeat(${WIDTH}, ${ledSize}px)`;
    matrix.style.gridTemplateRows = `repeat(${HEIGHT}, ${ledSize}px)`;
    matrix.style.gap = `${gap}px`;
    
    const totalLeds = WIDTH * HEIGHT;
    for (let i = 0; i < totalLeds; i++) {
        const led = document.createElement('div');
        led.className = 'led';
        led.style.width = `${ledSize}px`;
        led.style.height = `${ledSize}px`;
        matrix.appendChild(led);
    }
}

// Update the display from binary data
function updateDisplay(buffer) {
    const bytes = new Uint8Array(buffer);
    const leds = document.querySelectorAll('.led');
    const totalLeds = WIDTH * HEIGHT;
    
    let ledIndex = 0;
    
    for (let byteIndex = 0; byteIndex < bytes.length && ledIndex < totalLeds; byteIndex++) {
        const byte = bytes[byteIndex];
        
        // Each byte contains 8 LED states, MSB first
        for (let bit = 7; bit >= 0 && ledIndex < totalLeds; bit--) {
            const isOn = (byte & (1 << bit)) !== 0;
            
            if (leds[ledIndex]) {
                leds[ledIndex].classList.toggle('on', isOn);
            }
            
            ledIndex++;
        }
    }
}

// Clear all LEDs
function clearDisplay() {
    const leds = document.querySelectorAll('.led');
    leds.forEach(led => led.classList.remove('on'));
}

// Set status message
function setStatus(message, type = '') {
    const status = document.getElementById('status');
    status.textContent = message;
    status.className = 'status ' + type;
}

// Fetch display data from API
async function fetchDisplay() {
    const apiUrl = document.getElementById('apiUrl').value;
    const fetchBtn = document.getElementById('fetchBtn');
    
    fetchBtn.disabled = true;
    setStatus('Fetching...');
    
    try {
        const response = await fetch(apiUrl);
        
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }
        
        const buffer = await response.arrayBuffer();
        
        const expectedBytes = Math.ceil((WIDTH * HEIGHT) / 8);
        if (buffer.byteLength !== expectedBytes) {
            console.warn(`Expected ${expectedBytes} bytes, got ${buffer.byteLength}`);
        }
        
        updateDisplay(buffer);
        setStatus(`Updated (${buffer.byteLength} bytes)`, 'success');
        
    } catch (error) {
        console.error('Fetch error:', error);
        setStatus(`Error: ${error.message}`, 'error');
    } finally {
        fetchBtn.disabled = false;
    }
}

// Toggle auto-refresh
function toggleAutoRefresh() {
    const autoBtn = document.getElementById('autoBtn');
    
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
        autoRefreshInterval = null;
        autoBtn.textContent = 'Start Auto-Refresh';
        setStatus('Auto-refresh stopped');
    } else {
        const rate = getRefreshRate();
        fetchDisplay(); // Fetch immediately
        autoRefreshInterval = setInterval(fetchDisplay, rate);
        autoBtn.textContent = 'Stop Auto-Refresh';
        setStatus('Auto-refresh started', 'success');
    }
}

// Apply new matrix size
function applyMatrixSize() {
    const newWidth = parseInt(document.getElementById('matrixWidth').value, 10);
    const newHeight = parseInt(document.getElementById('matrixHeight').value, 10);
    const newPitch = parseFloat(document.getElementById('pixelPitch').value);
    const newColor = document.getElementById('ledColor').value;
    
    if (newWidth < 1 || newWidth > 256 || newHeight < 1 || newHeight > 256) {
        setStatus('Invalid resolution (1-256)', 'error');
        return;
    }
    
    if (isNaN(newPitch) || newPitch < 1) {
        setStatus('Invalid pixel pitch', 'error');
        return;
    }
    
    WIDTH = newWidth;
    HEIGHT = newHeight;
    PIXEL_PITCH = newPitch;
    LED_COLOR = newColor;
    updateLedColorStyles();
    initMatrix();
    setStatus(`${WIDTH}×${HEIGHT} @ P${PIXEL_PITCH}`, 'success');
}

// Update CSS custom property for LED color
function updateLedColorStyles() {
    document.documentElement.style.setProperty('--led-color', LED_COLOR);
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    initMatrix();
    
    document.getElementById('fetchBtn').addEventListener('click', fetchDisplay);
    document.getElementById('autoBtn').addEventListener('click', toggleAutoRefresh);
    document.getElementById('refreshRate').addEventListener('input', onRefreshRateChange);
    document.getElementById('applySize').addEventListener('click', applyMatrixSize);
});
