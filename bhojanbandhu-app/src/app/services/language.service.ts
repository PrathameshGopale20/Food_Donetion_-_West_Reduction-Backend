import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, forkJoin, map, Observable, tap } from 'rxjs';

export type AppLanguage = 'mr' | 'en';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly storageKey = 'bb_lang';
  private readonly bundles: { mr: Record<string, string>; en: Record<string, string> } = {
    mr: {},
    en: {}
  };

  private readonly currentSubject = new BehaviorSubject<AppLanguage>(this.readStoredLanguage());

  constructor(private readonly http: HttpClient) {}

  /** Load JSON bundles from assets (call once at startup). */
  loadTranslations(): Observable<boolean> {
    return forkJoin({
      mr: this.http.get<Record<string, string>>('assets/i18n/mr.json'),
      en: this.http.get<Record<string, string>>('assets/i18n/en.json')
    }).pipe(
      tap((data) => {
        this.bundles.mr = data.mr;
        this.bundles.en = data.en;
      }),
      map(() => true)
    );
  }

  get current$(): Observable<AppLanguage> {
    return this.currentSubject.asObservable();
  }

  get language(): AppLanguage {
    return this.currentSubject.value;
  }

  setLanguage(lang: AppLanguage): void {
    localStorage.setItem(this.storageKey, lang);
    this.currentSubject.next(lang);
  }

  toggle(): void {
    this.setLanguage(this.language === 'mr' ? 'en' : 'mr');
  }

  t(key: string): string {
    const dict = this.bundles[this.language];
    const value = dict?.[key];
    return value !== undefined && value !== '' ? value : key;
  }

  private readStoredLanguage(): AppLanguage {
    const raw = localStorage.getItem(this.storageKey);
    return raw === 'en' ? 'en' : 'mr';
  }
}
