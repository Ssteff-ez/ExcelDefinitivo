using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using ENTITY;

namespace BLL
{
    public class TelegramBotService
    {
        private TelegramBotClient _botClient;
        private CancellationTokenSource _cts;
        private readonly EstudianteService _estudianteService;
        private readonly DetalleCompraService _compraService;
        private readonly ReservaService _reservaService;

        private const string N8N_WEBHOOK_URL = "https://sheryn.app.n8n.cloud/webhook-test/telegram-voice";

        // Evento para enviar logs a la interfaz (opcional)
        public event Action<string> OnLog;

        public TelegramBotService()
        {
            _estudianteService = new EstudianteService();
            _compraService = new DetalleCompraService();
            _reservaService = new ReservaService();
        }

        public async Task<bool> IniciarBot(string token)
        {
            try
            {
                _botClient = new TelegramBotClient(token);
                _cts = new CancellationTokenSource();

                var me = await _botClient.GetMeAsync();
                Log($"✅ Bot activo como {me.Username}");

                _botClient.StartReceiving(
                    HandleUpdateAsync,
                    HandleErrorAsync,
                    new ReceiverOptions(),
                    _cts.Token
                );

                return true;
            }
            catch (Exception ex)
            {
                Log($"❌ Error al iniciar bot: {ex.Message}");
                return false;
            }
        }

        public void DetenerBot()
        {
            _cts?.Cancel();
            Log("🛑 Bot detenido");
        }

        private void Log(string mensaje)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {mensaje}");
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {mensaje}");
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken token)
        {
            try
            {
                // Manejar mensajes de voz
                if (update.Message?.Voice != null)
                {
                    Log($"🎤 Voz recibida de {update.Message.From?.Username}");
                    await ProcesarMensajeVoz(botClient, update.Message);
                    return;
                }

                if (update.Message == null || update.Message.Type != MessageType.Text)
                    return;

                var chatId = update.Message.Chat.Id;
                var message = update.Message.Text.ToLower().Trim();
                var user = update.Message.From?.Username ?? update.Message.From?.FirstName ?? "Usuario";

                Log($"💬 Mensaje de {user}: {message}");

                // MENÚ PRINCIPAL
                if (message == "/start" || message == "inicio" || message == "menu principal" ||
                    message == "hola" || message == "menú principal" || message == "menu")
                {
                    await MostrarMenuPrincipal(botClient, chatId, user);
                    return;
                }

                // REGISTRAR ESTUDIANTE
                if (message == "registrar estudiante" || message.Contains("registrar"))
                {
                    await RegistrarEstudiante(botClient, chatId, user);
                    return;
                }

                // COMPRAR ALMUERZOS
                if (message == "comprar almuerzos" || message.Contains("comprar"))
                {
                    await MostrarMenuCompras(botClient, chatId);
                    return;
                }

                // PROCESAR CANTIDAD DE ALMUERZOS
                if (int.TryParse(message, out int cantidad) && cantidad > 0 && cantidad <= 10)
                {
                    await ProcesarCompra(botClient, chatId, user, cantidad);
                    return;
                }

                // AGENDAR RESERVA
                if (message == "agendar reserva" || message.Contains("agendar"))
                {
                    await MostrarMenuTurnos(botClient, chatId);
                    return;
                }

                // SELECCIONAR TURNO
                if (message.Contains("turno"))
                {
                    await ProcesarReserva(botClient, chatId, user, message);
                    return;
                }

                // CONSULTAR MIS DATOS
                if (message == "consultar mis datos" || message.Contains("consultar"))
                {
                    await ConsultarDatos(botClient, chatId, user);
                    return;
                }

                // VER QR
                if (message == "ver qr" || message.Contains("ver qr") || message.Contains("qr"))
                {
                    await EnviarQRReserva(botClient, chatId, user);
                    return;
                }

                // ATRÁS
                if (message == "atras" || message == "atrás" || message == "volver")
                {
                    await MostrarMenuPrincipal(botClient, chatId, user);
                    return;
                }

                // MENSAJE POR DEFECTO
                await botClient.SendMessage(chatId,
                    "No entendí tu mensaje. Escribe */start* o *inicio* para ver las opciones disponibles.\n\n_💡 También puedes enviar mensajes de voz!_",
                    parseMode: ParseMode.Markdown);
            }
            catch (Exception ex)
            {
                Log($"❌ Error: {ex.Message}");
            }
        }

        private async Task MostrarMenuPrincipal(ITelegramBotClient botClient, long chatId, string user)
        {
            var menu = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "Registrar estudiante", "Comprar almuerzos" },
                new KeyboardButton[] { "Agendar reserva", "Consultar mis datos" },
                new KeyboardButton[] { "Ver QR" }
            })
            { ResizeKeyboard = true };

            await botClient.SendMessage(chatId,
                $"Hola {user}! 👋 Bienvenido al *Comedor Universitario SICU*.\n\n" +
                "Selecciona una opción:\n\n" +
                "_💡 También puedes enviar mensajes de voz!_",
                parseMode: ParseMode.Markdown,
                replyMarkup: menu);
        }

        private async Task RegistrarEstudiante(ITelegramBotClient botClient, long chatId, string username)
        {
            try
            {
                await botClient.SendMessage(chatId, "📝 Registrando estudiante...");

                // Crear estudiante con datos básicos
                var estudiante = new Estudiante
                {
                    Documento = Guid.NewGuid().ToString().Substring(0, 10),
                    TipoDocumento = "CC",
                    Nombres = username,
                    Apellidos = "Usuario Telegram",
                    Carrera = "Ingeniería de Sistemas",
                    Correo = $"{username.ToLower()}@sicu.edu.co",
                    Telefono = "3001234567",
                    Estado = "Activo"
                };

                var resultado = _estudianteService.Insertar(estudiante);

                if (resultado.Exito)
                {
                    await botClient.SendMessage(chatId,
                        $"✅ *¡Registro exitoso!*\n\n" +
                        $"📋 *Documento:* {estudiante.Documento}\n" +
                        $"👤 *Nombre:* {estudiante.NombreCompleto}\n" +
                        $"📧 *Correo:* {estudiante.Correo}\n" +
                        $"🎓 *Carrera:* {estudiante.Carrera}\n\n" +
                        "_Ahora puedes comprar almuerzos y agendar reservas._",
                        parseMode: ParseMode.Markdown);

                    Log($"✅ Estudiante registrado: {estudiante.NombreCompleto}");
                }
                else
                {
                    await botClient.SendMessage(chatId,
                        $"⚠️ {resultado.Mensaje}",
                        parseMode: ParseMode.Markdown);
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Error registrando estudiante: {ex.Message}");
                await botClient.SendMessage(chatId,
                    "❌ Error al registrar. Intenta nuevamente.");
            }
        }

        private async Task MostrarMenuCompras(ITelegramBotClient botClient, long chatId)
        {
            var menu = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "1", "2", "3" },
                new KeyboardButton[] { "4", "5", "6" },
                new KeyboardButton[] { "Atras" }
            })
            { ResizeKeyboard = true };

            await botClient.SendMessage(chatId,
                "🍽️ *¿Cuántos almuerzos deseas comprar?*\n\n" +
                "💰 Precio unitario: $5,000\n\n" +
                "Selecciona la cantidad:",
                parseMode: ParseMode.Markdown,
                replyMarkup: menu);
        }

        private async Task ProcesarCompra(ITelegramBotClient botClient, long chatId, string username, int cantidad)
        {
            try
            {
                // Buscar estudiante por nombre de usuario
                var resultadoEstudiantes = _estudianteService.BuscarPorNombre(username);

                if (!resultadoEstudiantes.Exito || resultadoEstudiantes.DataList == null || resultadoEstudiantes.DataList.Count == 0)
                {
                    await botClient.SendMessage(chatId,
                        "⚠️ No estás registrado. Por favor, selecciona *Registrar estudiante* primero.",
                        parseMode: ParseMode.Markdown);
                    return;
                }

                var estudiante = resultadoEstudiantes.DataList[0];
                decimal precioUnitario = 5000m;

                var compra = new DetalleCompra
                {
                    IdEstudiante = estudiante.IdEstudiante,
                    CantidadAlmuerzo = cantidad,
                    PrecioUnitario = precioUnitario,
                    FechaCompra = DateTime.Now,
                    EstadoFactura = "Pendiente"
                };

                compra.CalcularMontoTotal();

                var resultado = _compraService.Insertar(compra);

                if (resultado.Exito)
                {
                    await botClient.SendMessage(chatId,
                        $"✅ *¡Compra registrada!*\n\n" +
                        $"🎫 *Código:* {compra.CodigoCompra}\n" +
                        $"🍽️ *Cantidad:* {cantidad} almuerzo(s)\n" +
                        $"💰 *Total:* {compra.MontoTotalFormateado}\n" +
                        $"📅 *Fecha:* {compra.FechaCompraFormateada}\n" +
                        $"📊 *Estado:* {compra.EstadoFactura}\n\n" +
                        "_Ahora puedes agendar tus reservas diarias._",
                        parseMode: ParseMode.Markdown);

                    Log($"✅ Compra registrada: Código {compra.CodigoCompra} - {cantidad} almuerzos");
                }
                else
                {
                    await botClient.SendMessage(chatId,
                        $"⚠️ {resultado.Mensaje}");
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Error procesando compra: {ex.Message}");
                await botClient.SendMessage(chatId,
                    "❌ Error al procesar la compra. Intenta nuevamente.");
            }
        }

        private async Task MostrarMenuTurnos(ITelegramBotClient botClient, long chatId)
        {
            var menu = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "Turno 1 (11:30 AM)", "Turno 2 (12:00 PM)" },
                new KeyboardButton[] { "Turno 3 (12:30 PM)", "Turno 4 (1:00 PM)" },
                new KeyboardButton[] { "Atras" }
            })
            { ResizeKeyboard = true };

            await botClient.SendMessage(chatId,
                "⏰ *Selecciona tu turno de almuerzo:*\n\n" +
                "🕐 Turno 1: 11:30 AM\n" +
                "🕐 Turno 2: 12:00 PM\n" +
                "🕐 Turno 3: 12:30 PM\n" +
                "🕐 Turno 4: 1:00 PM",
                parseMode: ParseMode.Markdown,
                replyMarkup: menu);
        }

        private async Task ProcesarReserva(ITelegramBotClient botClient, long chatId, string username, string mensaje)
        {
            try
            {
                // Extraer número de turno
                int turno = 0;
                if (mensaje.Contains("1")) turno = 1;
                else if (mensaje.Contains("2")) turno = 2;
                else if (mensaje.Contains("3")) turno = 3;
                else if (mensaje.Contains("4")) turno = 4;

                if (turno == 0)
                {
                    await botClient.SendMessage(chatId, "⚠️ Turno no válido.");
                    return;
                }

                // Buscar estudiante
                var resultadoEstudiantes = _estudianteService.BuscarPorNombre(username);

                if (!resultadoEstudiantes.Exito || resultadoEstudiantes.DataList == null || resultadoEstudiantes.DataList.Count == 0)
                {
                    await botClient.SendMessage(chatId,
                        "⚠️ No estás registrado. Por favor, selecciona *Registrar estudiante* primero.",
                        parseMode: ParseMode.Markdown);
                    return;
                }

                var estudiante = resultadoEstudiantes.DataList[0];

                // Buscar compra pendiente
                var resultadoCompras = _compraService.ObtenerComprasPendientesPorEstudiante(estudiante.IdEstudiante);

                if (!resultadoCompras.Exito || resultadoCompras.DataList == null || resultadoCompras.DataList.Count == 0)
                {
                    await botClient.SendMessage(chatId,
                        "⚠️ No tienes almuerzos comprados. Primero debes *Comprar almuerzos*.",
                        parseMode: ParseMode.Markdown);
                    return;
                }

                var compra = resultadoCompras.DataList[0];

                // Crear reserva usando DAL directamente
                var reservaRepository = new DAL.ReservaRepository();

                var reserva = new Reserva
                {
                    IdEstudiante = estudiante.IdEstudiante,
                    FechaReserva = DateTime.Now,
                    Turno = turno,
                    Estado = "Pendiente",
                    CodigoCompra = compra.CodigoCompra
                };

                var resultado = reservaRepository.Insertar(reserva);

                if (resultado.Exito)
                {
                    string horaDisplay = turno == 1 ? "11:30 AM" :
                                       turno == 2 ? "12:00 PM" :
                                       turno == 3 ? "12:30 PM" : "1:00 PM";

                    await botClient.SendMessage(chatId,
                        $"✅ *¡Reserva confirmada!*\n\n" +
                        $"🎫 *ID:* {reserva.IdReserva}\n" +
                        $"⏰ *Turno:* {turno} ({horaDisplay})\n" +
                        $"📅 *Fecha:* {reserva.FechaReservaFormateada}\n" +
                        $"📊 *Estado:* {reserva.Estado}\n\n" +
                        "_Usa la opción 'Ver QR' para obtener tu código de acceso._",
                        parseMode: ParseMode.Markdown);

                    // Enviar QR automáticamente
                    await EnviarQRReserva(botClient, chatId, username);

                    Log($"✅ Reserva creada: ID {reserva.IdReserva} - Turno {turno}");
                }
                else
                {
                    await botClient.SendMessage(chatId,
                        $"⚠️ {resultado.Mensaje}");
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Error procesando reserva: {ex.Message}");
                await botClient.SendMessage(chatId,
                    "❌ Error al agendar reserva. Intenta nuevamente.");
            }
        }

        private async Task ConsultarDatos(ITelegramBotClient botClient, long chatId, string username)
        {
            try
            {
                var resultadoEstudiantes = _estudianteService.BuscarPorNombre(username);

                if (!resultadoEstudiantes.Exito || resultadoEstudiantes.DataList == null || resultadoEstudiantes.DataList.Count == 0)
                {
                    await botClient.SendMessage(chatId,
                        "⚠️ No estás registrado en el sistema.");
                    return;
                }

                var estudiante = resultadoEstudiantes.DataList[0];

                // Obtener compras
                var compras = _compraService.ObtenerPorEstudiante(estudiante.IdEstudiante);
                int totalCompras = compras.Exito && compras.DataList != null ? compras.DataList.Count : 0;

                // Obtener reservas
                var reservas = _reservaService.ObtenerPorEstudiante(estudiante.IdEstudiante);
                int totalReservas = reservas.Exito && reservas.DataList != null ? reservas.DataList.Count : 0;

                await botClient.SendMessage(chatId,
                    $"📋 *Tus Datos*\n\n" +
                    $"👤 *Nombre:* {estudiante.NombreCompleto}\n" +
                    $"📄 *Documento:* {estudiante.Documento}\n" +
                    $"📧 *Correo:* {estudiante.Correo}\n" +
                    $"🎓 *Carrera:* {estudiante.Carrera}\n" +
                    $"📊 *Estado:* {estudiante.Estado}\n\n" +
                    $"💰 *Compras:* {totalCompras}\n" +
                    $"📅 *Reservas:* {totalReservas}",
                    parseMode: ParseMode.Markdown);
            }
            catch (Exception ex)
            {
                Log($"❌ Error consultando datos: {ex.Message}");
                await botClient.SendMessage(chatId,
                    "❌ Error al consultar datos.");
            }
        }

        private async Task EnviarQRReserva(ITelegramBotClient botClient, long chatId, string username)
        {
            try
            {
                var resultadoEstudiantes = _estudianteService.BuscarPorNombre(username);

                if (!resultadoEstudiantes.Exito || resultadoEstudiantes.DataList == null || resultadoEstudiantes.DataList.Count == 0)
                {
                    await botClient.SendMessage(chatId, "⚠️ No estás registrado.");
                    return;
                }

                var estudiante = resultadoEstudiantes.DataList[0];
                var reservas = _reservaService.ObtenerPorEstudiante(estudiante.IdEstudiante);

                if (!reservas.Exito || reservas.DataList == null || reservas.DataList.Count == 0)
                {
                    await botClient.SendMessage(chatId,
                        "⚠️ No tienes reservas activas.");
                    return;
                }

                var reserva = reservas.DataList[0];

                // Generar datos del QR
                string datosQR = $"RESERVA-{reserva.IdReserva}|" +
                                $"ESTUDIANTE-{estudiante.NombreCompleto}|" +
                                $"TURNO-{reserva.Turno}|" +
                                $"FECHA-{reserva.FechaReservaFormateada}";

                // Generar imagen QR
                byte[] qrImageBytes = BotSicu.QR_SICU.GenerarQR(datosQR);

                using (var stream = new MemoryStream(qrImageBytes))
                {
                    await botClient.SendPhoto(
                        chatId: chatId,
                        photo: InputFile.FromStream(stream, $"QR_{reserva.IdReserva}.png"),
                        caption: $"🎫 *Tu Código QR*\n\n" +
                                $"📋 *ID Reserva:* {reserva.IdReserva}\n" +
                                $"⏰ *Turno:* {reserva.TurnoDisplay}\n" +
                                $"📅 *Fecha:* {reserva.FechaReservaFormateada}\n\n" +
                                $"_Presenta este código al ingresar al comedor._",
                        parseMode: ParseMode.Markdown
                    );
                }

                Log($"✅ QR enviado para reserva {reserva.IdReserva}");
            }
            catch (Exception ex)
            {
                Log($"❌ Error generando QR: {ex.Message}");
                await botClient.SendMessage(chatId, "❌ Error al generar QR.");
            }
        }

        private async Task ProcesarMensajeVoz(ITelegramBotClient botClient, Message message)
        {
            var chatId = message.Chat.Id;
            var username = message.From?.Username ?? message.From?.FirstName ?? "Usuario";

            try
            {
                await botClient.SendChatActionAsync(chatId, ChatAction.Typing);
                var msgProcessing = await botClient.SendTextMessageAsync(chatId, "🎤 Procesando tu mensaje de voz...");

                var fileId = message.Voice.FileId;
                var fileInfo = await botClient.GetFileAsync(fileId);

                using (var memoryStream = new MemoryStream())
                {
                    await botClient.DownloadFile(fileInfo.FilePath, memoryStream);
                    byte[] audioBytes = memoryStream.ToArray();

                    Log($"Audio: {audioBytes.Length} bytes de {username}");
                    await EnviarAudioAn8n(botClient, chatId, audioBytes, username);
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Error procesando voz: {ex.Message}");
                await botClient.SendTextMessageAsync(chatId,
                    "❌ Lo siento, hubo un error al procesar tu mensaje de voz.");
            }
        }

        private async Task EnviarAudioAn8n(ITelegramBotClient botClient, long chatId, byte[] audioBytes, string username)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(60);

                    var content = new MultipartFormDataContent();
                    var audioContent = new ByteArrayContent(audioBytes);
                    audioContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/ogg");
                    content.Add(audioContent, "audio", "voice.ogg");
                    content.Add(new StringContent(chatId.ToString()), "chatId");
                    content.Add(new StringContent(username), "username");

                    Log($"📤 Enviando audio a n8n...");

                    var response = await httpClient.PostAsync(N8N_WEBHOOK_URL, content);

                    if (response.IsSuccessStatusCode)
                    {
                        Log("✅ Audio procesado exitosamente");
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        Log($"❌ Error en n8n: {errorContent}");
                        await botClient.SendTextMessageAsync(chatId,
                            "⚠️ Hubo un problema al procesar tu audio.");
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Error enviando a n8n: {ex.Message}");
            }
        }

        private Task HandleErrorAsync(ITelegramBotClient botClient, Exception ex, CancellationToken token)
        {
            Log($"❌ Error del bot: {ex.Message}");
            return Task.CompletedTask;
        }
    }
}