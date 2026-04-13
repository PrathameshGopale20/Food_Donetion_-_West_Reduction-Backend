import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Injectable({
  providedIn: 'root'
})
export class LanguageService {
  private readonly storageKey = 'bb_lang';

  constructor(private readonly translate: TranslateService) {}

  init() {
    this.translate.addLangs(['mr', 'en']);
    this.translate.setDefaultLang('mr');

    const saved = localStorage.getItem(this.storageKey);
    const lang = saved === 'en' || saved === 'mr' ? saved : 'mr';
    this.translate.use(lang);
  }

  get current(): 'mr' | 'en' {
    const lang = this.translate.currentLang || this.translate.getDefaultLang() || 'mr';
    return lang === 'en' ? 'en' : 'mr';
  }

  setLanguage(lang: 'mr' | 'en') {
    localStorage.setItem(this.storageKey, lang);
    this.translate.use(lang);
  }

  toggle() {
    this.setLanguage(this.current === 'mr' ? 'en' : 'mr');
  }
}
