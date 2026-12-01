using UnityEngine;

namespace CiberEscape3D
{
    // Textos originales para la actividad; no se reproducen los juegos de INCIBE.
    public static class CyberContent
    {
        public const int NumberOfChallenges = 4;
        public static readonly string[] Titles = {
          "1. Laboratorio de mensajes", "2. Correo sospechoso",
          "3. Identidad digital", "4. Bóveda de acceso"
        };
        public static readonly string[] Situations = {
          "Ves un chat donde se burlan continuamente de una compañera. Nadie sabe si pedir ayuda.",
          "Un correo parece venir del colegio. Pide tu contraseña para no perder tu cuenta y muestra un enlace acortado.",
          "Alguien ha creado un perfil idéntico al de un amigo y escribe a otras personas pidiendo fotos privadas.",
          "Un jugador usa la misma clave en todos sus servicios y desactiva la verificación adicional."
        };
        public static readonly string[,] Options = {
          {"Guardar pruebas, no reenviar y hablar con una persona adulta de confianza", "Responder con insultos para defenderla", "Difundir capturas entre todos los contactos"},
          {"Abrir el enlace y probar si funciona", "Entrar por la web conocida y consultar al centro por otro canal", "Contestar con la contraseña para confirmar"},
          {"Verificar por un canal ya conocido, bloquear y reportar el perfil falso", "Enviarle información personal para averiguar quién es", "Compartir el perfil para que lo vea todo el mundo"},
          {"Usar claves únicas y MFA o llaves de acceso cuando estén disponibles", "Compartir la contraseña entre compañeros", "Poner la misma clave corta en todas las cuentas"}
        };
        public static readonly int[] Correct = {0,1,0,0};
        public static readonly string[] Lessons = {
          "Frente al ciberacoso: conserva evidencias, no aumentes su difusión, pide ayuda y utiliza las herramientas de bloqueo y reporte.",
          "El phishing apela a la urgencia. No introduzcas credenciales desde enlaces inesperados: comprueba el remitente y usa una vía oficial.",
          "Ante una suplantación: confirma la identidad por otro canal, evita responder al perfil falso y comunícalo a un adulto o a la plataforma.",
          "Usa contraseñas únicas o passkeys, y activa MFA cuando sea posible. Nunca compartas códigos de verificación."
        };
        public static readonly string[] StationTags = {"MENSAJES","PHISHING","IDENTIDAD","ACCESO"};
        public static readonly Color[] Colors = {new Color(.10f,.83f,.82f),new Color(.98f,.66f,.16f),new Color(.70f,.42f,.93f),new Color(.30f,.70f,1f)};
        public static bool CorrectAnswer(int challenge, int answer) =>
            challenge>=0 && challenge<NumberOfChallenges && answer>=0 && answer<3 && Correct[challenge]==answer;
    }
}
