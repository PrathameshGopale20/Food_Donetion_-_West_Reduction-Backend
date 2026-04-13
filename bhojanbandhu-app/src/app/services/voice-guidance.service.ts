import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class VoiceGuidanceService {
  private readonly lang = 'mr-IN';

  speak(text: string): void {
    if (typeof window === 'undefined' || !window.speechSynthesis) {
      return;
    }
    window.speechSynthesis.cancel();
    const u = new SpeechSynthesisUtterance(text);
    u.lang = this.lang;
    u.rate = 0.95;
    window.speechSynthesis.speak(u);
  }

  donorPostFood(): void {
    this.speak('अन्न दान करण्यासाठी येथे क्लिक करा');
  }

  ngoAcceptFood(): void {
    this.speak('अन्न घ्या');
  }

  volunteerDelivered(): void {
    this.speak('डिलिव्हरी पूर्ण झाली');
  }
}
