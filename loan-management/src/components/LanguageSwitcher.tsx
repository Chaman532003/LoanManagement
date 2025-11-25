import { useTranslation } from 'react-i18next';
import { Globe } from 'lucide-react'
import axios from '../config/axios';
import { API_ENDPOINTS } from '../config/api';

const languages = [
  { code: 'en', name: 'English' },
  { code: 'kn', name: 'ಕನ್ನಡ' },
  { code: 'hi', name: 'हिंदी' },
  { code: 'ta', name: 'தமிழ்' },
  { code: 'te', name: 'తెలుగు' },
  { code: 'ml', name: 'മലയാളം' }
];

export default function LanguageSwitcher() {
  const { i18n } = useTranslation();

  const changeLanguage = (lng: string) => {
    i18n.changeLanguage(lng);
    localStorage.setItem('language', lng);
    
    axios.post(API_ENDPOINTS.USER_PREFERENCES, { key: 'language', value: lng }).catch(() => {});
  };

  return (
    <div className="relative group">
      <button className="p-2 rounded-lg hover:bg-gray-100 dark:hover:bg-[#2a2a4e] transition-all">
        <Globe className="w-5 h-5 text-gray-700 dark:text-white" />
      </button>
      <div className="absolute left-0 mt-2 w-40 bg-white dark:bg-[#1a1a2e] backdrop-blur-xl border border-gray-200 dark:border-[#2a2a4e] rounded-lg shadow-lg opacity-0 invisible group-hover:opacity-100 group-hover:visible transition-all z-50">
        {languages.map((lang) => (
          <button
            key={lang.code}
            onClick={() => changeLanguage(lang.code)}
            className={`w-full px-4 py-2 text-left hover:bg-gray-100 dark:hover:bg-[#2a2a4e] transition-colors first:rounded-t-lg last:rounded-b-lg ${
              i18n.language === lang.code ? 'bg-blue-50 dark:bg-blue-900/40 text-blue-600 dark:text-blue-300' : 'text-gray-700 dark:text-white'
            }`}
          >
            {lang.name}
          </button>
        ))}
      </div>
    </div>
  );
}
