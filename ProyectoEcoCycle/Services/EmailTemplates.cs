using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Services
{
    public static class EmailTemplates
    {
        public static string Bienvenida(Usuario usuario)
        {
            return $@"
                    <div style='font-family:Segoe UI,Arial,sans-serif;background:#f4f7f9;padding:35px;'>

                        <div style='max-width:700px;margin:auto;background:white;border-radius:14px;
                                    overflow:hidden;box-shadow:0 10px 30px rgba(0,0,0,.08);'>

                            <div style='background:linear-gradient(135deg,#198754,#2ecc71);
                                        padding:30px;text-align:center;color:white;'>

                                <h1 style='margin:0;font-size:34px;'>
                                    ♻ EcoCycle
                                </h1>

                                <p style='margin-top:12px;font-size:17px;opacity:.95;'>
                                    Plataforma Inteligente de Gestión de Reciclaje
                                </p>

                            </div>

                            <div style='padding:40px;color:#333;'>

                                <h2 style='color:#198754;margin-top:0;'>
                                    ¡Bienvenido a EcoCycle!
                                </h2>

                                <p>

                                    Hola <strong>{usuario.Nombre}</strong>,

                                </p>

                                <p>

                                    Nos complace darte la bienvenida a la comunidad de
                                    <strong>EcoCycle</strong>.

                                    Tu cuenta ha sido creada correctamente y ya puedes comenzar
                                    a disfrutar de todas las funcionalidades de la plataforma.

                                </p>

                                <div style='background:#eef9f1;
                                            border-left:5px solid #198754;
                                            border-radius:8px;
                                            padding:18px;
                                            margin:30px 0;'>

                                    <strong>¿Qué puedes hacer ahora?</strong>

                                    <ul style='margin-top:12px;line-height:28px;'>

                                        <li>♻ Registrar donaciones de materiales reciclables.</li>

                                        <li>🎁 Acumular EcoPuntos por cada donación aprobada.</li>

                                        <li>🏆 Canjear tus puntos por recompensas.</li>

                                        <li>📊 Consultar el historial de tus donaciones.</li>

                                        <li>🔔 Recibir notificaciones sobre el estado de tus entregas.</li>

                                    </ul>

                                </div>

                                <table style='width:100%;
                                              border-collapse:collapse;
                                              margin:30px 0;
                                              border:1px solid #e5e5e5;'>

                                    <tr style='background:#f8f9fa;'>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            <strong>Nombre</strong>
                                        </td>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            {usuario.Nombre}
                                        </td>

                                    </tr>

                                    <tr>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            <strong>Correo electrónico</strong>
                                        </td>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            {usuario.Correo}
                                        </td>

                                    </tr>

                                    <tr style='background:#f8f9fa;'>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            <strong>Fecha de registro</strong>
                                        </td>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            {DateTime.Now:dd/MM/yyyy HH:mm}
                                        </td>

                                    </tr>

                                    <tr>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            <strong>Estado de la cuenta</strong>
                                        </td>

                                        <td style='padding:14px;border:1px solid #e5e5e5;color:#198754;font-weight:bold;'>
                                            Activa
                                        </td>

                                    </tr>

                                </table>

                                <div style='background:#fff8e1;
                                            border:1px solid #ffe082;
                                            border-radius:8px;
                                            padding:18px;
                                            margin:30px 0;'>

                                    <strong>Recomendación de seguridad</strong>

                                    <p style='margin-top:10px;margin-bottom:0;'>

                                        Protege tu cuenta manteniendo tu contraseña en un lugar seguro
                                        y evita compartir tus credenciales con otras personas.

                                    </p>

                                </div>

                                <p>

                                    Gracias por confiar en EcoCycle.

                                    Cada acción que realizas dentro de nuestra plataforma contribuye
                                    al cuidado del medio ambiente y al desarrollo de una comunidad
                                    comprometida con el reciclaje.

                                </p>

                                <br/>

                                <p>

                                    Atentamente,<br/><br/>

                                    <strong>Departamento de Atención al Usuario</strong><br/>

                                    EcoCycle

                                </p>

                            </div>

                            <div style='background:#1f2937;
                                        color:#d1d5db;
                                        padding:30px;
                                        text-align:center;'>

                                <h2 style='margin:0;color:white;'>
                                    ♻ EcoCycle
                                </h2>

                                <p style='margin:12px 0;font-size:14px;'>
                                    Tecnología para un futuro más sostenible.
                                </p>

                                <div style='height:1px;
                                            background:#4b5563;
                                            width:75%;
                                            margin:20px auto;'>
                                </div>

                                <p style='font-size:13px;margin:0;'>
                                    © 2026 EcoCycle. Todos los derechos reservados.
                                </p>

                                <p style='font-size:12px;margin-top:12px;'>

                                    Este correo fue generado automáticamente por la plataforma EcoCycle.
                                    Por favor, no respondas a este mensaje.

                                </p>

                                <p style='font-size:12px;margin-top:10px;'>

                                    Si necesitas ayuda, comunícate con el equipo de soporte de EcoCycle.

                                </p>

                                <p style='font-size:11px;color:#9ca3af;margin-top:20px;line-height:18px;'>

                                    La información contenida en este correo es confidencial
                                    y está destinada exclusivamente al destinatario.
                                    Si recibiste este mensaje por error,
                                    elimínalo inmediatamente.

                                </p>

                            </div>

                        </div>

                    </div>";
        }
        public static string PasswordCambiada(Usuario usuario)
        {
            return $@"
                <div style='font-family:Segoe UI,Arial,sans-serif;background:#f4f7f9;padding:35px;'>

                    <div style='max-width:700px;margin:auto;background:white;border-radius:14px;overflow:hidden;
                                box-shadow:0 10px 30px rgba(0,0,0,.08);'>

                        <div style='background:linear-gradient(135deg,#198754,#28a745);padding:28px;text-align:center;color:white;'>

                            <h1 style='margin:0;font-size:32px;'>♻ EcoCycle</h1>

                            <p style='margin-top:10px;font-size:16px;opacity:.95;'>
                                Seguridad de tu cuenta
                            </p>

                        </div>

                        <div style='padding:40px;color:#333;'>

                            <h2 style='color:#198754;margin-top:0;'>
                                Tu contraseña fue actualizada correctamente
                            </h2>

                            <p>
                                Hola <strong>{usuario.Nombre}</strong>,
                            </p>

                            <p>
                                Queremos informarte que la contraseña de tu cuenta de
                                <strong>EcoCycle</strong> fue modificada correctamente.
                            </p>

                            <div style='background:#f8f9fa;
                                        border-left:5px solid #198754;
                                        padding:18px;
                                        margin:30px 0;
                                        border-radius:6px;'>

                                <strong>Resumen de la actividad</strong>

                                <table style='width:100%;margin-top:15px;border-collapse:collapse;'>

                                    <tr>
                                        <td style='padding:8px 0;width:170px;'><strong>Acción:</strong></td>
                                        <td>Contraseña actualizada</td>
                                    </tr>

                                    <tr>
                                        <td style='padding:8px 0;'><strong>Fecha:</strong></td>
                                        <td>{DateTime.Now:dd/MM/yyyy HH:mm}</td>
                                    </tr>

                                    <tr>
                                        <td style='padding:8px 0;'><strong>Estado:</strong></td>
                                        <td style='color:#198754;font-weight:bold;'>Completado</td>
                                    </tr>

                                </table>

                            </div>

                            <p>
                                Si realizaste este cambio, no es necesario realizar ninguna otra acción.
                            </p>

                            <div style='background:#fff8e1;
                                        border:1px solid #ffe082;
                                        border-radius:8px;
                                        padding:18px;
                                        margin:30px 0;'>

                                <strong>¿No reconoces esta actividad?</strong>

                                <p style='margin-top:10px;margin-bottom:0;'>

                                    Si tú <strong>no realizaste este cambio</strong>,
                                    te recomendamos iniciar sesión inmediatamente y modificar
                                    nuevamente tu contraseña para proteger tu cuenta.

                                </p>

                            </div>

                            <p>
                                Gracias por utilizar <strong>EcoCycle</strong> y por confiar
                                en nuestra plataforma.
                            </p>

                            <br/>

                            <p style='margin-bottom:0;'>

                                Atentamente,<br/>

                                <strong>Equipo EcoCycle</strong><br/>

                                Plataforma de Gestión de Reciclaje

                            </p>

                        </div>

                    <div style='background:#1f2937;
                                color:#d1d5db;
                                padding:30px;
                                text-align:center;'>

                        <h2 style='margin:0;color:white;'>
                            ♻ EcoCycle
                        </h2>

                        <p style='margin:12px 0;font-size:14px;'>
                            Tecnología para un futuro más sostenible.
                        </p>

                        <div style='height:1px;
                                    background:#4b5563;
                                    width:75%;
                                    margin:20px auto;'>
                        </div>

                        <p style='font-size:13px;margin:0;'>
                            © 2026 EcoCycle. Todos los derechos reservados.
                        </p>

                        <p style='font-size:12px;margin-top:12px;'>

                            Este correo fue generado automáticamente por la plataforma EcoCycle.
                            Por favor, no respondas a este mensaje.

                        </p>

                        <p style='font-size:12px;margin-top:10px;'>

                            Si no reconoces esta actividad o necesitas ayuda,
                            comunícate con el equipo de soporte de EcoCycle.

                        </p>

                        <p style='font-size:11px;
                                  color:#9ca3af;
                                  margin-top:20px;
                                  line-height:18px;'>

                            La información contenida en este correo es confidencial
                            y está destinada exclusivamente al destinatario.
                            Si recibiste este mensaje por error,
                            elimínalo inmediatamente.

                        </p>

                    </div>";
        }
        public static string CuentaEliminada(Usuario usuario)
        {
            return $@"
                        <div style='font-family:Segoe UI,Arial,sans-serif;background:#f4f7f9;padding:35px;'>

                            <div style='max-width:700px;margin:auto;background:white;border-radius:14px;
                                        overflow:hidden;box-shadow:0 10px 30px rgba(0,0,0,.08);'>

                                <div style='background:linear-gradient(135deg,#dc3545,#c82333);
                                            padding:30px;text-align:center;color:white;'>

                                    <h1 style='margin:0;font-size:34px;'>
                                        ♻ EcoCycle
                                    </h1>

                                    <p style='margin-top:12px;font-size:17px;opacity:.95;'>
                                        Confirmación de eliminación de cuenta
                                    </p>

                                </div>

                                <div style='padding:40px;color:#333;'>

                                    <h2 style='color:#dc3545;margin-top:0;'>
                                        Tu cuenta ha sido eliminada
                                    </h2>

                                    <p>

                                        Hola <strong>{usuario.Nombre}</strong>,

                                    </p>

                                    <p>

                                        Te confirmamos que la solicitud para eliminar tu cuenta de
                                        <strong>EcoCycle</strong> fue procesada correctamente.

                                    </p>

                                    <div style='background:#fff5f5;
                                                border-left:5px solid #dc3545;
                                                border-radius:8px;
                                                padding:18px;
                                                margin:30px 0;'>

                                        <strong>Resumen de la operación</strong>

                                        <table style='width:100%;
                                                      margin-top:15px;
                                                      border-collapse:collapse;'>

                                            <tr>
                                                <td style='padding:8px 0;width:180px;'>
                                                    <strong>Cuenta</strong>
                                                </td>

                                                <td>
                                                    {usuario.Correo}
                                                </td>
                                            </tr>

                                            <tr>

                                                <td style='padding:8px 0;'>
                                                    <strong>Estado</strong>
                                                </td>

                                                <td style='color:#dc3545;font-weight:bold;'>
                                                    Eliminada
                                                </td>

                                            </tr>

                                            <tr>

                                                <td style='padding:8px 0;'>
                                                    <strong>Fecha</strong>
                                                </td>

                                                <td>
                                                    {DateTime.Now:dd/MM/yyyy HH:mm}
                                                </td>

                                            </tr>

                                        </table>

                                    </div>

                                    <div style='background:#fff8e1;
                                                border:1px solid #ffe082;
                                                border-radius:8px;
                                                padding:18px;
                                                margin:30px 0;'>

                                        <strong>¿No realizaste esta acción?</strong>

                                        <p style='margin-top:10px;margin-bottom:0;'>

                                            Si consideras que esta eliminación fue realizada sin tu autorización,
                                            te recomendamos comunicarte con el equipo de soporte de EcoCycle
                                            lo antes posible.

                                        </p>

                                    </div>

                                    <p>

                                        Lamentamos verte partir.

                                        Gracias por haber formado parte de la comunidad EcoCycle
                                        y por contribuir al cuidado del medio ambiente durante el
                                        tiempo que utilizaste nuestra plataforma.

                                    </p>

                                    <p>

                                        Esperamos poder darte nuevamente la bienvenida en el futuro.

                                    </p>

                                    <br/>

                                    <p>

                                        Atentamente,<br/><br/>

                                        <strong>Equipo EcoCycle</strong><br/>

                                        Plataforma Inteligente de Gestión de Reciclaje

                                    </p>

                                </div>

                                <div style='background:#1f2937;
                                            color:#d1d5db;
                                            padding:30px;
                                            text-align:center;'>

                                    <h2 style='margin:0;color:white;'>
                                        ♻ EcoCycle
                                    </h2>

                                    <p style='margin:12px 0;font-size:14px;'>
                                        Tecnología para un futuro más sostenible.
                                    </p>

                                    <div style='height:1px;
                                                background:#4b5563;
                                                width:75%;
                                                margin:20px auto;'>
                                    </div>

                                    <p style='font-size:13px;margin:0;'>
                                        © 2026 EcoCycle. Todos los derechos reservados.
                                    </p>

                                    <p style='font-size:12px;margin-top:12px;'>

                                        Este correo fue generado automáticamente por la plataforma EcoCycle.
                                        Por favor, no respondas a este mensaje.

                                    </p>

                                    <p style='font-size:12px;margin-top:10px;'>

                                        Si tienes dudas sobre esta operación,
                                        comunícate con el equipo de soporte de EcoCycle.

                                    </p>

                                    <p style='font-size:11px;color:#9ca3af;margin-top:20px;line-height:18px;'>

                                        La información contenida en este correo es confidencial
                                        y está destinada exclusivamente al destinatario.
                                        Si recibiste este mensaje por error,
                                        elimínalo inmediatamente.

                                    </p>

                                </div>

                            </div>

                        </div>";
        }
        public static string DonacionAprobada(
            Usuario usuario,
            int puntos)
        {
            return $@"
                <div style='font-family:Segoe UI,Arial,sans-serif;background:#f4f7f9;padding:35px;'>

                    <div style='max-width:700px;margin:auto;background:white;border-radius:14px;
                                overflow:hidden;box-shadow:0 10px 30px rgba(0,0,0,.08);'>

                        <div style='background:linear-gradient(135deg,#198754,#2ecc71);
                                    padding:30px;text-align:center;color:white;'>

                            <h1 style='margin:0;font-size:34px;'>
                                ♻ EcoCycle
                            </h1>

                            <p style='margin-top:12px;font-size:17px;opacity:.95;'>
                                Confirmación de donación aprobada
                            </p>

                        </div>

                        <div style='padding:40px;color:#333;'>

                            <h2 style='color:#198754;margin-top:0;'>
                                🎉 ¡Tu donación fue aprobada!
                            </h2>

                            <p>

                                Hola <strong>{usuario.Nombre}</strong>,

                            </p>

                            <p>

                                Nos complace informarte que nuestro equipo revisó tu entrega y
                                <strong>ha sido aprobada exitosamente.</strong>

                            </p>

                            <div style='background:#eef9f1;
                                        border-left:5px solid #198754;
                                        border-radius:8px;
                                        padding:20px;
                                        margin:30px 0;
                                        text-align:center;'>

                                <div style='font-size:48px;'>
                                    🏆
                                </div>

                                <h2 style='color:#198754;margin:10px 0 5px;'>
                                    +{puntos} EcoPuntos
                                </h2>

                                <p style='margin:0;color:#555;'>
                                    Ya fueron acreditados a tu cuenta.
                                </p>

                            </div>

                            <table style='width:100%;
                                          border-collapse:collapse;
                                          margin:30px 0;
                                          border:1px solid #e5e5e5;'>

                                <tr style='background:#f8f9fa;'>

                                    <td style='padding:14px;border:1px solid #e5e5e5;'>
                                        <strong>Estado</strong>
                                    </td>

                                    <td style='padding:14px;border:1px solid #e5e5e5;color:#198754;font-weight:bold;'>
                                        Aprobada
                                    </td>

                                </tr>

                                <tr>

                                    <td style='padding:14px;border:1px solid #e5e5e5;'>
                                        <strong>Puntos obtenidos</strong>
                                    </td>

                                    <td style='padding:14px;border:1px solid #e5e5e5;'>
                                        {puntos} EcoPuntos
                                    </td>

                                </tr>

                                <tr style='background:#f8f9fa;'>

                                    <td style='padding:14px;border:1px solid #e5e5e5;'>
                                        <strong>Fecha de aprobación</strong>
                                    </td>

                                    <td style='padding:14px;border:1px solid #e5e5e5;'>
                                        {DateTime.Now:dd/MM/yyyy HH:mm}
                                    </td>

                                </tr>

                            </table>

                            <div style='background:#e8f5ff;
                                        border:1px solid #b9e0ff;
                                        border-radius:8px;
                                        padding:18px;
                                        margin:30px 0;'>

                                <strong>¿Qué puedes hacer ahora?</strong>

                                <ul style='margin-top:12px;line-height:28px;'>

                                    <li>Consultar tu saldo de EcoPuntos.</li>

                                    <li>Canjear recompensas disponibles.</li>

                                    <li>Registrar nuevas donaciones.</li>

                                    <li>Seguir acumulando puntos para obtener mejores beneficios.</li>

                                </ul>

                            </div>

                            <p>

                                Gracias por contribuir activamente con el cuidado del medio ambiente.

                                Cada material reciclado representa un paso más hacia un futuro sostenible.

                            </p>

                            <br/>

                            <p>

                                Atentamente,<br/><br/>

                                <strong>Departamento de Validación de Donaciones</strong><br/>

                                EcoCycle

                            </p>

                        </div>

                        <div style='background:#1f2937;
                                    color:#d1d5db;
                                    padding:30px;
                                    text-align:center;'>

                            <h2 style='margin:0;color:white;'>
                                ♻ EcoCycle
                            </h2>

                            <p style='margin:12px 0;font-size:14px;'>
                                Tecnología para un futuro más sostenible.
                            </p>

                            <div style='height:1px;background:#4b5563;width:75%;margin:20px auto;'></div>

                            <p style='font-size:13px;margin:0;'>
                                © 2026 EcoCycle. Todos los derechos reservados.
                            </p>

                            <p style='font-size:12px;margin-top:12px;'>

                                Este correo fue generado automáticamente por EcoCycle.
                                Por favor, no respondas a este mensaje.

                            </p>

                            <p style='font-size:11px;color:#9ca3af;margin-top:20px;line-height:18px;'>

                                La información contenida en este correo es confidencial
                                y está destinada exclusivamente al destinatario.

                            </p>

                        </div>

                    </div>

                </div>";
        }
        public static string DonacionRechazada(
            Usuario usuario,
            string comentario)
        {
            comentario = string.IsNullOrWhiteSpace(comentario)
                ? "No se proporcionó un comentario por parte del administrador."
                : comentario;

            return $@"
                    <div style='font-family:Segoe UI,Arial,sans-serif;background:#f4f7f9;padding:35px;'>

                        <div style='max-width:700px;margin:auto;background:white;border-radius:14px;
                                    overflow:hidden;box-shadow:0 10px 30px rgba(0,0,0,.08);'>

                            <div style='background:linear-gradient(135deg,#dc3545,#c82333);
                                        padding:30px;text-align:center;color:white;'>

                                <h1 style='margin:0;font-size:34px;'>
                                    ♻ EcoCycle
                                </h1>

                                <p style='margin-top:12px;font-size:17px;opacity:.95;'>
                                    Resultado de la revisión de tu donación
                                </p>

                            </div>

                            <div style='padding:40px;color:#333;'>

                                <h2 style='color:#dc3545;margin-top:0;'>
                                    Tu donación no fue aprobada
                                </h2>

                                <p>

                                    Hola <strong>{usuario.Nombre}</strong>,

                                </p>

                                <p>

                                    Después de revisar la información de tu entrega,
                                    nuestro equipo determinó que en esta ocasión
                                    <strong>la donación no cumple con los criterios necesarios para su aprobación.</strong>

                                </p>

                                <div style='background:#fff5f5;
                                            border-left:5px solid #dc3545;
                                            border-radius:8px;
                                            padding:20px;
                                            margin:30px 0;'>

                                    <strong>Motivo de la revisión</strong>

                                    <p style='margin-top:12px;margin-bottom:0;'>

                                        {comentario}

                                    </p>

                                </div>

                                <table style='width:100%;
                                              border-collapse:collapse;
                                              margin:30px 0;
                                              border:1px solid #e5e5e5;'>

                                    <tr style='background:#f8f9fa;'>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            <strong>Estado</strong>
                                        </td>

                                        <td style='padding:14px;border:1px solid #e5e5e5;
                                                   color:#dc3545;font-weight:bold;'>
                                            Rechazada
                                        </td>

                                    </tr>

                                    <tr>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            <strong>Fecha de revisión</strong>
                                        </td>

                                        <td style='padding:14px;border:1px solid #e5e5e5;'>
                                            {DateTime.Now:dd/MM/yyyy HH:mm}
                                        </td>

                                    </tr>

                                </table>

                                <div style='background:#eef6ff;
                                            border:1px solid #c8ddff;
                                            border-radius:8px;
                                            padding:20px;
                                            margin:30px 0;'>

                                    <strong>¿Qué puedes hacer ahora?</strong>

                                    <ul style='margin-top:12px;line-height:28px;'>

                                        <li>Revisar las observaciones indicadas por el administrador.</li>

                                        <li>Corregir la información de tu donación si es necesario.</li>

                                        <li>Registrar una nueva donación cuando esté lista para revisión.</li>

                                        <li>Continuar participando en EcoCycle y seguir contribuyendo al reciclaje.</li>

                                    </ul>

                                </div>

                                <p>

                                    El rechazo de esta donación no afecta el estado de tu cuenta.
                                    Agradecemos tu interés en seguir participando dentro de la comunidad EcoCycle.

                                </p>

                                <p>

                                    Nuestro objetivo es garantizar un proceso de validación transparente
                                    y justo para todos los usuarios.

                                </p>

                                <br/>

                                <p>

                                    Atentamente,<br/><br/>

                                    <strong>Departamento de Validación de Donaciones</strong><br/>

                                    EcoCycle

                                </p>

                            </div>

                            <div style='background:#1f2937;
                                        color:#d1d5db;
                                        padding:30px;
                                        text-align:center;'>

                                <h2 style='margin:0;color:white;'>
                                    ♻ EcoCycle
                                </h2>

                                <p style='margin:12px 0;font-size:14px;'>
                                    Tecnología para un futuro más sostenible.
                                </p>

                                <div style='height:1px;background:#4b5563;width:75%;margin:20px auto;'></div>

                                <p style='font-size:13px;margin:0;'>
                                    © 2026 EcoCycle. Todos los derechos reservados.
                                </p>

                                <p style='font-size:12px;margin-top:12px;'>

                                    Este correo fue generado automáticamente por EcoCycle.
                                    Por favor, no respondas a este mensaje.

                                </p>

                                <p style='font-size:12px;margin-top:10px;'>

                                    Si tienes alguna duda sobre esta revisión,
                                    comunícate con el equipo de soporte de EcoCycle.

                                </p>

                                <p style='font-size:11px;color:#9ca3af;margin-top:20px;line-height:18px;'>

                                    La información contenida en este correo es confidencial y está destinada
                                    exclusivamente al destinatario. Si recibiste este mensaje por error,
                                    elimínalo inmediatamente.

                                </p>

                            </div>

                        </div>

                    </div>";
        }
    }
}
